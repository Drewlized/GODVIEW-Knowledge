using System;
using System.IO;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace GodviewGuides;

/// <summary>Minimal OBS client for the obs-websocket 5 protocol. One request at a time, no extra packages.</summary>
public sealed class ObsClient : IAsyncDisposable
{
    readonly ClientWebSocket socket = new();
    readonly SemaphoreSlim gate = new(1, 1);
    static readonly TimeSpan Limit = TimeSpan.FromSeconds(5);

    // A timeout ends this connection, and the request may still have been carried out. Reconnect and read the state before sending again.
    static async Task<T> Timed<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(Limit);
        try { return await work(limit.Token); }
        catch (Exception e) when (limit.IsCancellationRequested && !ct.IsCancellationRequested && e is OperationCanceledException or WebSocketException)
        { throw new TimeoutException("OBS did not answer in time.", e); }
    }

    public static Task<ObsClient> Connect(string? password, int port = 4455, CancellationToken ct = default) =>
        Timed(limited => Open(password, port, limited), ct);

    static async Task<ObsClient> Open(string? password, int port, CancellationToken ct)
    {
        var client = new ObsClient();
        try
        {
            client.socket.Options.AddSubProtocol("obswebsocket.json");
            await client.socket.ConnectAsync(new Uri($"ws://127.0.0.1:{port}"), ct);
            var hello = await client.Receive(0, ct);
            var identify = new JsonObject { ["rpcVersion"] = 1, ["eventSubscriptions"] = 0 };
            if (hello["authentication"] is JsonObject auth)
            {
                if (string.IsNullOrEmpty(password)) throw new InvalidOperationException("OBS requires its WebSocket password.");
                identify["authentication"] = Authenticate(password, (string)auth["salt"]!, (string)auth["challenge"]!);
            }
            await client.Send(1, identify, ct);
            await client.Receive(2, ct);
            return client;
        }
        catch { await client.DisposeAsync(); throw; }
    }

    public static string Authenticate(string password, string salt, string challenge)
    {
        static string Hash(string s) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
        return Hash(Hash(password + salt) + challenge);
    }

    public Task<JsonObject> Request(string type, JsonObject? data = null, CancellationToken ct = default) =>
        Timed(limited => Ask(type, data, limited), ct);

    async Task<JsonObject> Ask(string type, JsonObject? data, CancellationToken ct)
    {
        await gate.WaitAsync(ct);
        try
        {
            string id = Guid.NewGuid().ToString("N");
            var body = new JsonObject { ["requestType"] = type, ["requestId"] = id };
            if (data != null) body["requestData"] = data.DeepClone(); // a node can have only one parent
            await Send(6, body, ct);
            while (true)
            {
                var reply = await Receive(7, ct);
                if ((string?)reply["requestId"] != id) continue;
                var status = reply["requestStatus"]!;
                if (!(bool)status["result"]!) throw new InvalidOperationException($"OBS refused {type}: {status["code"]} {status["comment"]}");
                return reply["responseData"] as JsonObject ?? [];
            }
        }
        finally { gate.Release(); }
    }

    /// <summary>Switches scene and confirms OBS reports it.</summary>
    public async Task<bool> SwitchScene(string scene, CancellationToken ct = default)
    {
        await Request("SetCurrentProgramScene", new() { ["sceneName"] = scene }, ct);
        for (int i = 0; i < 10; i++) // only the question is repeated, never the change
        {
            var now = await Request("GetCurrentProgramScene", null, ct);
            if ((string?)now["sceneName"] == scene) return true;
            await Task.Delay(100, ct);
        }
        return false;
    }

    Task Send(int op, JsonObject d, CancellationToken ct) => socket.SendAsync(
        Encoding.UTF8.GetBytes(new JsonObject { ["op"] = op, ["d"] = d }.ToJsonString()), WebSocketMessageType.Text, true, ct);

    async Task<JsonObject> Receive(int op, CancellationToken ct)
    {
        var buffer = new byte[16384];
        while (true)
        {
            using var message = new MemoryStream();
            WebSocketReceiveResult part;
            do
            {
                part = await socket.ReceiveAsync(buffer, ct);
                if (part.MessageType == WebSocketMessageType.Close)
                    throw new InvalidOperationException($"OBS closed the connection: {(int?)part.CloseStatus} {part.CloseStatusDescription}");
                message.Write(buffer, 0, part.Count);
                if (message.Length > 8 << 20) throw new InvalidOperationException("OBS reply too large.");
            } while (!part.EndOfMessage);
            var node = JsonNode.Parse(message.ToArray())!;
            if ((int)node["op"]! == op) return node["d"]!.AsObject();
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            using var limit = new CancellationTokenSource(1000);
            if (socket.State == WebSocketState.Open) await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, null, limit.Token);
        }
        catch (Exception e) when (e is WebSocketException or OperationCanceledException) { }
        socket.Dispose();
        gate.Dispose();
    }
}

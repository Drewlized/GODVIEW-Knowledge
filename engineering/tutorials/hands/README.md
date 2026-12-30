# Hand tracking implementation tutorial

![Conceptual hands flow](../../../visuals/topics/hands.svg)

[All tutorials](../README.md) · [Goal and sources](../../goal-map/hands.md)

## What it does

Hand tracking estimates landmarks on a hand from an image. MediaPipe returns 21 landmarks per detected hand, plus handedness and world coordinates. The [landmark diagram](../../../archive/expanded-2026-12-29/figures/01-11.md) identifies the points. The [original research pages](../../../archive/expanded-2026-12-29/topics/hands.md) provide more context.

## Read and try the upstream tutorial

- [Google Hand Landmarker guide](https://developers.google.com/edge/mediapipe/solutions/vision/hand_landmarker) explains modes, outputs, model bundles and confidence options.
- [Google Python tutorial](https://developers.google.com/edge/mediapipe/solutions/vision/hand_landmarker?tab=python) provides setup and examples.
- [Gesture Recognizer guide](https://developers.google.com/edge/mediapipe/solutions/vision/gesture_recognizer) describes an alternative that also classifies gestures.

For a small offline exercise, use [read_landmarks.py](read_landmarks.py). Create a compatible Python environment, install MediaPipe using the upstream setup instructions, and obtain the Hand Landmarker model bundle from the guide. Use a local image you have permission to process. From this directory run

```powershell
python read_landmarks.py --model C:\models\hand_landmarker.task --image C:\fixtures\hand.jpg
```

The program prints image dimensions and normalized landmarks. An image with no detected hand returns an empty `hands` array. This example uses still images and does not control the desktop. It has not been run against a model in this session.

## Existing GODVIEW integration

[Gestures.cs](https://github.com/Drewlized/Godview/blob/main/src/Gestures.cs) already contains `HandFrame.Parse`, the pure `GestureFilter.Step` state machine, preview rendering and a camera worker launcher. It expects a JSON array containing a monotonic time in milliseconds, image aspect ratio and either zero or 21 XY points. `Tick` takes the latest pending frame and resets stale tracking. The launcher expects `camera/runtime/python.exe` and `camera/tracker.py` beside the executable. Those worker files were not tracked in the inspected application checkout. Check the separately provisioned runtime and its packaging before changing the protocol.

The standalone tutorial output is diagnostic JSON and is not directly compatible with `HandFrame.Parse`.

## Apply the improvement

1. Inspect the installed worker and confirm its clock, landmark order, image aspect ratio and mirroring convention. Preserve the current frame contract.
2. Use MediaPipe video or live-stream mode for a camera worker. The live-stream mode requires a callback and may drop frames when busy. Keep the newest result and use monotonic timestamps.
3. Compare the existing geometric gesture filter with a small calibration or smoothing change. The filter already uses palm-relative distances, dwell time and reacquisition resets. Avoid introducing a second conflicting filter.
4. First display the landmarks in preview. Compare mirrored and unmirrored fixtures and check hand loss, reacquisition, jitter and frame age. Keep desktop control disabled during these checks.
5. Record the exact application revision, changed symbols, measured results and remaining hardware checks in the relevant [research ledger](../../RESEARCH-EXECUTION-LEDGER.md) entry.

## Integration sketch

The existing filter measures a pinch relative to palm size. A diagnostic can calculate the same ratio from a valid frame. This example is for a preview readout inside the existing C# project.

```csharp
static double? PreviewPinchRatio(HandFrame frame)
{
    if (frame.Points.Length != 21) return null;
    double Distance(int a, int b)
    {
        var p = frame.Points[a];
        var q = frame.Points[b];
        double dx = (p.X - q.X) * frame.Aspect;
        double dy = p.Y - q.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
    double palm = Math.Max(Distance(0, 9), Distance(5, 17));
    return palm > 0 ? Distance(4, 8) / palm : null;
}
```

Points 4 and 8 are the thumb and index tips. A smaller ratio indicates a closer pinch. The production filter also considers timing and gesture state. This snippet is an illustrative diagnostic and has not been compiled here.

## Acceptance and limits

Use synthetic frames to check ratio scale, missing hands and stale timestamps. For physical acceptance, use a consenting operator and measure frame age, jitter, false gesture detections and recovery across lighting and camera positions. Report the hardware and sample size. Keep camera images local and avoid storing them by default.

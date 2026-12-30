const fs = require('fs');
function quantile(sorted, p) {
  const i = (sorted.length - 1) * p, lo = Math.floor(i), hi = Math.ceil(i);
  return sorted[lo] + (sorted[hi] - sorted[lo]) * (i - lo);
}
function summarize(rows) {
  const groups = new Map();
  for (const row of rows) {
    for (const k of ['model', 'hardware', 'workload', 'mode'])
      if (typeof row[k] !== 'string' || !row[k].trim()) throw Error('Missing ' + k);
    if (!['cold', 'warm'].includes(row.mode) || typeof row.success !== 'boolean')
      throw Error('Invalid mode or success');
    for (const k of ['tokens', 'decode_ms', 'first_ms', 'total_ms'])
      if (!Number.isFinite(row[k]) || row[k] < 0) throw Error('Invalid ' + k);
    if (!Number.isInteger(row.tokens) || row.tokens < 1 || row.decode_ms <= 0 ||
        row.total_ms < row.first_ms) throw Error('Invalid timing or token count');
    const key = JSON.stringify([row.model, row.hardware, row.workload, row.mode]);
    if (!groups.has(key)) groups.set(key, []);
    groups.get(key).push(row);
  }
  return [...groups].map(([key, values]) => {
    const [model, hardware, workload, mode] = JSON.parse(key);
    const latency = values.map(r => r.total_ms).sort((a, b) => a - b);
    const first = values.map(r => r.first_ms).sort((a, b) => a - b);
    const tokens = values.reduce((s, r) => s + r.tokens, 0);
    const ms = values.reduce((s, r) => s + r.decode_ms, 0);
    return {model, hardware, workload, mode, samples: values.length,
      success_rate: values.filter(r => r.success).length / values.length,
      decode_tok_s: tokens * 1000 / ms, first_p50_ms: quantile(first, .5),
      total_p50_ms: quantile(latency, .5),
      total_p95_ms: values.length >= 20 ? quantile(latency, .95) : null};
  });
}
if (process.argv[2] === '--self-test') {
  const assert = require('assert');
  const row = {model:'synthetic', hardware:'fixture', workload:'text', mode:'warm',
    tokens:20, decode_ms:40, first_ms:10, total_ms:50, success:true};
  const [result] = summarize([row, {...row, success:false}]);
  assert.strictEqual(result.decode_tok_s, 500);
  assert.strictEqual(result.success_rate, .5);
  assert.strictEqual(result.total_p95_ms, null);
  assert.throws(() => summarize([{...row, decode_ms:0}]));
  console.log('Timing summary self-test passed');
} else {
  if (!process.argv[2]) throw Error('Usage: node summarize-runs.cjs measurements.jsonl');
  const rows = fs.readFileSync(process.argv[2], 'utf8').split(/\r?\n/)
    .filter(line => line.trim()).map(line => JSON.parse(line));
  if (!rows.length) throw Error('No measurements');
  console.log(JSON.stringify(summarize(rows), null, 2));
}

const fs = require('fs'), path = require('path'), assert = require('assert');
const base = path.join(__dirname, '..', 'examples', 'data');
function load(name) {
  return fs.readFileSync(path.join(base, name + '.jsonl'), 'utf8').split(/\r?\n/)
    .filter(line => line.trim()).map((line, i) => {
      const row = JSON.parse(line);
      assert(typeof row.id === 'string' && row.id && typeof row.group === 'string' && row.group, name + ':' + (i+1));
      assert(Array.isArray(row.messages) && row.messages.length === 2);
      assert.deepStrictEqual(row.messages.map(m => m.role), ['user', 'assistant']);
      assert(row.messages.every(m => typeof m.content === 'string' && m.content.trim()));
      return row;
    });
}
const train = load('train'), validation = load('validation');
assert(train.length && validation.length);
const all = [...train, ...validation];
assert.strictEqual(new Set(all.map(r => r.id)).size, all.length, 'Duplicate IDs');
const groups = new Set(train.map(r => r.group));
assert(validation.every(r => !groups.has(r.group)), 'Scenario group leaks across splits');
console.log('Dataset valid: ' + train.length + ' training, ' + validation.length + ' validation records');

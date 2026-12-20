#!/usr/bin/env node
const { spawnSync } = require('node:child_process');
const { chmodSync, statSync } = require('node:fs');
const { join } = require('node:path');

const windows = process.platform === 'win32';
const exe = join(__dirname, 'runtime', windows ? 'framepress.exe' : 'framepress');
// npm may strip execute permissions from files outside package.json's bin map.
if (!windows && !(statSync(exe).mode & 0o100)) chmodSync(exe, 0o755);
const result = spawnSync(exe, process.argv.slice(2), { stdio: 'inherit' });
if (result.error) console.error(result.error.message);
process.exitCode = result.status ?? 1;

#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
version=${1:?Usage: pack.sh X.Y.Z [RID ...]}
shift
[[ $version =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || exit 2
if (( $# == 0 )); then set -- osx-arm64 osx-x64 win-x64 win-arm64; fi
out="$PWD/artifacts/npm"
mkdir -p "$out"
for rid in "$@"; do
  case "$rid" in
    osx-arm64|osx-x64) os=darwin ;;
    win-arm64|win-x64) os=win32 ;;
    *) echo "Unsupported RID: $rid" >&2; exit 2 ;;
  esac
  dir=$(mktemp -d "$out/$rid.XXXXXX")
  dotnet publish cli -c Release -r "$rid" --self-contained true \
    -p:Version="$version" -p:DebugType=None -p:DebugSymbols=false -p:NuGetAuditMode=all -o "$dir/runtime"
  compgen -G "$dir/runtime/Magick.Native-*" >/dev/null || { echo "Missing Magick.NET for $rid" >&2; exit 1; }
  cp packaging/npm/framepress.cjs "$dir/"
  cat > "$dir/package.json" <<JSON
{
  "name": "framepress-cli-$rid",
  "version": "$version",
  "os": ["$os"],
  "cpu": ["${rid#*-}"],
  "bin": { "framepress": "framepress.cjs" }
}
JSON
  (cd "$dir" && npm pack --silent --ignore-scripts --pack-destination "$out")
done

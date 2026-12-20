#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
version=${1:?Expected a version}
arch=${2:?Expected arm64 or x64}
if [[ "$arch" == x64 ]]; then machine=x86_64; else machine=arm64; fi
test "$(uname -m)" = "$machine"

work=$(mktemp -d "$PWD/artifacts/gui/macos.XXXXXX")
app="$work/Framepress.app"
contents="$app/Contents"
mkdir -p "$contents/MacOS" "$contents/Resources"
cp artifacts/gui/publish/PngToJpegConverter "$contents/MacOS/"
cp Assets/Framepress.icns "$contents/Resources/"
cp packaging/macos/Info.plist "$contents/Info.plist"
plutil -insert CFBundleShortVersionString -string "$version" "$contents/Info.plist"
plutil -insert CFBundleVersion -string "$version" "$contents/Info.plist"
codesign --force --sign - "$app"
zip="$PWD/artifacts/gui/PngToJpegConverter-v$version-macos-$arch.zip"
ditto -c -k --keepParent "$app" "$zip"

# Test what users extract, including the bundle signature and executable bit.
ditto -x -k "$zip" "$work/extracted"
installed="$work/extracted/Framepress.app"
codesign --verify --strict --verbose "$installed"
icon=$(plutil -extract CFBundleIconFile raw "$installed/Contents/Info.plist")
iconutil -c iconset "$installed/Contents/Resources/$icon" -o "$work/Framepress.iconset"
exe="$installed/Contents/MacOS/PngToJpegConverter"
lipo "$exe" -verify_arch "$machine"
"$exe" --self-test

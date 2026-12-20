# Framepress

[![GitHub Actions：桌面版建置、測試與發布](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/package.yml/badge.svg)](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/package.yml)
[![GitHub Actions：CLI 自動發布](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/publish-cli.yml/badge.svg)](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/publish-cli.yml)
[![GitHub Actions：npm 安裝與轉檔測試](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/npm-release.yml/badge.svg?branch=main)](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/npm-release.yml) · [GUI 測試結果](#桌面版建置測試與發布) · [CLI 測試結果](#npm-安裝與轉檔測試)

Framepress 可將多張圖片轉成 JPEG。桌面版支援本機圖片和圖片網址，命令列版（CLI）可批次處理本機檔案、資料夾和管線輸入。

## 下載

### 桌面版 v1.2.0（GUI）

請依電腦的處理器選擇 ZIP，完整解壓縮後開啟程式。四個版本都內含 .NET，無須另行安裝。

| 作業系統 | 處理器 | 下載 | 解壓縮後開啟 | GUI 測試 |
| --- | --- | --- | --- | :---: |
| macOS | Apple Silicon（M 系列） | [macOS ARM64](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/v1.2.0/PngToJpegConverter-v1.2.0-macos-arm64.zip) | `Framepress.app` | [通過](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50615083533/job/156179938114) |
| macOS | Intel | [macOS x64](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/v1.2.0/PngToJpegConverter-v1.2.0-macos-x64.zip) | `Framepress.app` | [通過](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50615083533/job/156179938015) |
| Windows | Intel / AMD 64 位元 | [Windows x64](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/v1.2.0/PngToJpegConverter-v1.2.0-win-x64.zip) | `PngToJpegConverter.exe` | [通過](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50615083533/job/156179938073) |
| Windows | ARM64 | [Windows ARM64](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/v1.2.0/PngToJpegConverter-v1.2.0-win-arm64.zip) | `PngToJpegConverter.exe` | [通過](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50615083533/job/156179937881) |

macOS 版使用臨時簽章，未經 Apple 公證。Windows 版未使用發行者憑證簽署。首次開啟時，系統可能會顯示警告。

[最新桌面版](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/latest) · [SHA-256 校驗清單](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/v1.2.0/SHA256SUMS.txt) · [v1.2.0 建置、測試與發布紀錄](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50615083533)

### Framepress CLI v1.0.2（npm 安裝）

先安裝 Node.js 和 npm，執行 `node -p "process.arch"` 確認架構。每個 `.tgz` 都內含對應平台的 .NET 執行環境。安裝後可離線轉檔。

| 系統 | Node.js 架構 | npm 安裝包 |
| --- | --- | --- |
| macOS Apple Silicon | `arm64` | [osx-arm64](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.2/framepress-cli-osx-arm64-1.0.2.tgz) |
| macOS Intel | `x64` | [osx-x64](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.2/framepress-cli-osx-x64-1.0.2.tgz) |
| Windows Intel / AMD | `x64` | [win-x64](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.2/framepress-cli-win-x64-1.0.2.tgz) |
| Windows ARM64 | `arm64` | [win-arm64](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.2/framepress-cli-win-arm64-1.0.2.tgz) |

[版本說明](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/tag/cli-v1.0.2) · [SHA-256 校驗清單](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.2/SHA256SUMS.txt) · [CLI 使用範例](#framepress-cli)

**macOS 終端機**（Apple Silicon，Intel 請將 `osx-arm64` 改為 `osx-x64`）

```sh
npm install -g --prefix "$HOME/.local" --allow-remote=root --ignore-scripts https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.2/framepress-cli-osx-arm64-1.0.2.tgz
export PATH="$HOME/.local/bin:$PATH"
framepress --help
```

**Windows CMD**（ARM64 請將 `win-x64` 改為 `win-arm64`）

```bat
npm install -g --prefix "%USERPROFILE%\.local" --allow-remote=root --ignore-scripts https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.2/framepress-cli-win-x64-1.0.2.tgz
set "PATH=%USERPROFILE%\.local;%PATH%"
framepress --help
```

**Windows PowerShell**（ARM64 請將 `win-x64` 改為 `win-arm64`）

```powershell
npm.cmd install -g --prefix "$HOME\.local" --allow-remote=root --ignore-scripts https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.2/framepress-cli-win-x64-1.0.2.tgz
$env:Path = "$HOME\.local;$env:Path"
framepress.cmd --help
```

以上 PATH 設定只對目前的終端機生效。重新開啟後可再執行設定 PATH 的那一行。以 `framepress -r "photos/*.png" -q 90 -o JPEG` 批次轉檔，PowerShell 可使用 `framepress.cmd`。

#### npm 安裝與轉檔測試

GitHub Actions 在發布 v1.0.2 前先安裝各平台的建置產物，發布後再從 GitHub Releases 下載並重測。兩輪都使用 `--ignore-scripts`，並確認 PNG 和 TIFF 樣本都能轉成 256 × 256 的 JPEG。

| 平台 | npm 安裝 | PNG → JPEG | TIFF → JPEG | 發布後測試紀錄 |
| --- | :---: | :---: | :---: | --- |
| macOS Apple Silicon（ARM64） | ✅ 通過 | ✅ 通過 | ✅ 通過 | [GitHub Actions](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50599796000/job/156132442311) |
| macOS Intel（x64） | ✅ 通過 | ✅ 通過 | ✅ 通過 | [GitHub Actions](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50599796000/job/156132442313) |
| Windows x64 | ✅ 通過 | ✅ 通過 | ✅ 通過 | [GitHub Actions](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50599796000/job/156132442303) |
| Windows ARM64 | ✅ 通過 | ✅ 通過 | ✅ 通過 | [GitHub Actions](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50599796000/job/156132442335) |

Windows 兩個架構均使用 CMD 轉換 PNG，使用 PowerShell 轉換 TIFF。[查看 v1.0.2 建置、測試與發布紀錄](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/runs/50599796000)

### 舊版 Framepress CLI v1.0.0（ZIP，未包含本次安全更新）

依作業系統和處理器選擇 ZIP。請完整解壓縮並保留所有檔案，無須另裝 .NET。

| 系統 | 處理器 | 下載 |
| --- | --- | --- |
| macOS | Apple Silicon（M 系列） | [framepress-osx-arm64.zip](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.0/framepress-osx-arm64.zip) |
| macOS | Intel | [framepress-osx-x64.zip](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.0/framepress-osx-x64.zip) |
| Windows | Intel / AMD 64 位元 | [framepress-win-x64.zip](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.0/framepress-win-x64.zip) |
| Windows | ARM64 | [framepress-win-arm64.zip](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.0/framepress-win-arm64.zip) |

[CLI 使用範例](#framepress-cli) · [版本說明](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/tag/cli-v1.0.0) · [SHA-256 校驗清單](https://github.com/goldshoot0720/PNGtoJPEGconverter/releases/download/cli-v1.0.0/SHA256SUMS.txt)

## 桌面版功能

- 可一次多選任意數量的圖片檔案
- 可將圖片或資料夾拖入匯入區，並在轉換清單中切換預覽
- 可選擇輸入資料夾，自動掃描可支援的圖片
- 可選擇是否包含子資料夾
- 可輸入圖片網址或本機圖片路徑並加入轉換清單
- 預覽會顯示所選圖片的檔名與像素尺寸
- 可選擇輸出資料夾；未選擇時，本機檔案輸出到原資料夾，網址圖片輸出到程式資料夾
- 支援 PNG、JPEG、WebP、AVIF、BMP、GIF、TIFF、HEIC/HEIF 等常見格式轉 JPEG
- 調整 JPEG 品質 1% 到 100%，預設 100%
- 透明區域會以白底合成後輸出，避免 JPEG 透明度遺失造成黑底
- 同名輸出檔會自動加上流水號，避免覆蓋既有檔案

## ImageMagick

程式已內建 Magick.NET 以支援更多圖片格式。若遇到仍無法解碼的特殊格式，請手動安裝 ImageMagick：

https://imagemagick.org/script/download.php#windows

安裝後重新開啟程式再試。

## 執行

```powershell
dotnet run
```

## 建置

```powershell
dotnet build
```

## Framepress CLI

以下範例使用 npm 安裝的 CLI。請在目前目錄建立 `photos` 資料夾，並放入 `sample.png` 和其他圖片。第一行只轉換單張圖片，第二行會搜尋所有子資料夾中的 PNG，將 JPEG 品質設為 90，並自動建立「JPEG 圖片」輸出資料夾。

### macOS 終端機

```sh
framepress "photos/sample.png" -o JPEG
framepress -r "photos/*.png" -q 90 -o "JPEG 圖片"
```

### Windows CMD

```bat
framepress "photos\sample.png" -o JPEG
framepress -r "photos\*.png" -q 90 -o "JPEG 圖片"
```

### Windows PowerShell

```powershell
framepress.cmd "photos\sample.png" -o JPEG
framepress.cmd -r "photos\*.png" -q 90 -o "JPEG 圖片"
```

若使用舊版 ZIP，請在解壓縮目錄執行，將上述指令開頭改為 macOS 的 `./framepress` 或 Windows 的 `.\framepress.exe`。

### 選項與結束代碼

可列出多個本機圖片或資料夾，以空格分隔。用 `-r` 包含子資料夾，`-q` 設定品質（1–100，預設 100），`-o` 指定集中輸出的資料夾，省略時存到各來源檔旁。同名檔會加上 `-1`、`-2` 等編號。資料夾掃描也包含 JPEG，重複執行時建議將輸出放在掃描範圍外。

使用 `--help` 查看說明。成功路徑寫到標準輸出，錯誤寫到標準錯誤。結束代碼 0 表示成功，1 表示部分或全部失敗，2 表示參數錯誤。

### 依檔名篩選或透過管線轉檔

請將含有萬用字元的路徑放在雙引號內，讓 Framepress 統一比對。只有檔名部分支援 `*`（任意長度）和 `?`（一個字元），比對時忽略大小寫。`--stdin` 逐行讀取 UTF-8 路徑，每行一筆，行內不加引號。可搭配命令列路徑，重複的完整路徑只處理一次。以下範例沿用目前目錄中的 `photos` 資料夾。

**macOS 終端機**

```sh
find photos -iname '*.png' | framepress --stdin -o JPEG
```

**Windows CMD**（使用中文管線時先切換至 UTF-8）

```bat
chcp 65001
dir /b /s /a-d "photos\*.png" | framepress --stdin -o JPEG
```

**PowerShell**（Windows PowerShell 5.1 請設定管線編碼）

```powershell
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)
Get-ChildItem photos -Recurse -File -Filter *.png |
    Select-Object -ExpandProperty FullName |
    framepress.cmd --stdin -o JPEG
```

## 從原始碼建置 CLI

在專案根目錄使用 .NET 8 SDK 或更新版本建置。以下指令會產生含執行環境的版本，請保留整個輸出資料夾。

### macOS 終端機（Apple Silicon，Intel 請改用 osx-x64）

```sh
dotnet publish cli -c Release -r osx-arm64 --self-contained true -o artifacts/cli
./artifacts/cli/framepress "Assets/Framepress.png" -q 90 -o "JPEG 圖片"
```

### Windows（ARM64 請將 win-x64 換成 win-arm64）

```powershell
dotnet publish cli -c Release -r win-x64 --self-contained true -o artifacts/cli
.\artifacts\cli\framepress.exe "Assets\Framepress.png" -q 90 -o "JPEG 圖片"
```

## 桌面版建置、測試與發布

[Build and release Framepress GUI](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/package.yml) 會在 `main` 的桌面版程式、共用圖片套件或打包設定變更時執行，也能在 Actions 頁面選擇 **Run workflow** 手動驗證。這兩種方式都會產生供下載的測試檔，並保留現有的 GitHub Releases。

1. 在 macOS 和 Windows 各自的 ARM64、x64 執行環境建置單一執行檔。macOS 版會組裝成 `Framepress.app` 並加上臨時簽章。
2. 解壓縮每個 ZIP，檢查程式架構與圖示。macOS 會驗證簽章，Windows 會額外檢查主視窗標題。
3. 啟動解壓後的 GUI，透過 `--self-test` 匯入並預覽同名 PNG 和 TIFF，確認兩張圖片各自輸出為 256 × 256 的 JPEG，且沒有互相覆蓋。

維護者推送新的 `vX.Y.Z` 標籤時，工作流程會使用標籤指定的版本重新建置。四個平台全數通過後，才會將四個 ZIP 和 `SHA256SUMS.txt` 發布至 GitHub Releases，標為 **Latest**，再下載發布檔核對 SHA-256。CLI 使用獨立的 `cli-vX.Y.Z` 標籤。

### 在本機驗證桌面版

完整解壓縮後，在包含程式的資料夾開啟終端機。自我測試會開啟主視窗，在暫存資料夾完成上述轉檔測試後自動關閉。結束代碼 `0` 代表通過。

**macOS 終端機**

```sh
./Framepress.app/Contents/MacOS/PngToJpegConverter --self-test
echo $?
```

**Windows PowerShell**

```powershell
$app = Start-Process .\PngToJpegConverter.exe -ArgumentList '--self-test' -PassThru -Wait
$app.ExitCode
```

## 自動發布 CLI

維護者將新的 `cli-vX.Y.Z` 標籤推送至 GitHub 後，[Publish Framepress CLI](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/publish-cli.yml) 會自動執行以下步驟。

1. 從標籤取得版本號，分別執行 `dotnet publish` 和 `npm pack`，產生四個自帶 .NET 的安裝包。
2. 在對應的 macOS 和 Windows 執行環境安裝套件並測試轉檔。任一平台失敗就停止發布。
3. 將四個通過測試的 `.tgz` 和 `SHA256SUMS.txt` 上傳至 GitHub Releases。套件以 GitHub 下載網址安裝，桌面版保留 Latest 標記。
4. 從公開網址重新安裝並測試四個平台。這一步在發布後執行，失敗時已發布的檔案仍會保留。

若只想驗證已發布的套件，可在 [Test released npm packages](https://github.com/goldshoot0720/PNGtoJPEGconverter/actions/workflows/npm-release.yml) 選擇 **Run workflow**。版本欄位留空會測試最近發布的 CLI 正式版，也可輸入指定版本，例如 `1.0.2`。

要在本機試打包，請在專案根目錄用 Bash 執行 `bash packaging/npm/pack.sh 1.0.2`。安裝包會存入 `artifacts/npm/`，不會上傳。只打包單一平台時，可在版本號後加上平台代號，例如 `osx-arm64`。

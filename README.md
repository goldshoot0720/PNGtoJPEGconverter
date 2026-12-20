# avaloniaPNGtoJPEGconverter

一款基於 Avalonia 的桌面小程式，可批次選取圖片、輸入圖片網址，並轉換成 JPEG。

## 下載

Windows x64 和 Apple Silicon Mac 都可下載內含 .NET 執行環境的 ZIP。解壓縮後，在 Windows 執行 `PngToJpegConverter.exe`，在 macOS 開啟 `Framepress.app`。[下載最新版本](https://github.com/goldshoot0720/avaloniaPNGtoJPEGconverter/releases/latest)

## 功能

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

在專案根目錄使用 .NET 8 SDK 或更新版本建置。以下指令會產生含執行環境的版本，請保留整個輸出資料夾。

### macOS 終端機（Apple Silicon，Intel 請改用 osx-x64）

```sh
dotnet publish cli -c Release -r osx-arm64 --self-contained true -o artifacts/cli
./artifacts/cli/framepress "Assets/Framepress.png" -q 90 -o "JPEG 圖片"
```

### Windows x64（CMD 和 PowerShell 通用）

```powershell
dotnet publish cli -c Release -r win-x64 --self-contained true -o artifacts/cli
.\artifacts\cli\framepress.exe "Assets\Framepress.png" -q 90 -o "JPEG 圖片"
```

可列出多個本機圖片或資料夾，以空格分隔。用 `-r` 包含子資料夾，`-q` 設定品質（1–100，預設 100），`-o` 指定集中輸出的資料夾，省略時存到各來源檔旁。同名檔會加上 `-1`、`-2` 等編號。資料夾掃描也包含 JPEG，重複執行時建議將輸出放在掃描範圍外。

使用 `--help` 查看說明。成功路徑寫到標準輸出，錯誤寫到標準錯誤。結束代碼 0 表示成功，1 表示部分或全部失敗，2 表示參數錯誤。

### 依檔名篩選或透過管線轉檔

請將含有萬用字元的路徑放在雙引號內，讓 Framepress 統一比對。只有檔名部分支援 `*`（任意長度）和 `?`（一個字元），比對時忽略大小寫。`--stdin` 逐行讀取 UTF-8 路徑，每行一筆，行內不加引號。可搭配命令列路徑，重複的完整路徑只處理一次。以下範例在專案根目錄執行。

**macOS 終端機**

```sh
./artifacts/cli/framepress -r "Assets/*.png" -o "JPEG 圖片"
find Assets -iname '*.png' | ./artifacts/cli/framepress --stdin -o JPEG
```

**Windows CMD**（使用中文管線時先切換至 UTF-8）

```bat
chcp 65001
artifacts\cli\framepress.exe -r "Assets\*.png" -o "JPEG 圖片"
dir /b /s /a-d "Assets\*.png" | artifacts\cli\framepress.exe --stdin -o JPEG
```

**PowerShell**（Windows PowerShell 5.1 請設定管線編碼）

```powershell
.\artifacts\cli\framepress.exe -r "Assets\*.png" -o "JPEG 圖片"
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)
Get-ChildItem Assets -Recurse -File -Filter *.png |
    Select-Object -ExpandProperty FullName |
    .\artifacts\cli\framepress.exe --stdin -o JPEG
```

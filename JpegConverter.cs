using ImageMagick;
using SkiaSharp;
#if MAGICK_NET_14
using AlphaAction = ImageMagick.AlphaOption;
#endif

namespace PngToJpegConverter;

internal static class JpegConverter
{
    internal static void ConvertImageToJpeg(string sourcePath, string outputPath, int quality)
    {
        try
        {
            using var input = File.OpenRead(sourcePath);
            using var bitmap = SKBitmap.Decode(input);
            if (bitmap is null)
            {
                throw new InvalidOperationException("無法使用 SkiaSharp 讀取圖片。");
            }

            using var surface = SKSurface.Create(new SKImageInfo(bitmap.Width, bitmap.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.White);
            canvas.DrawBitmap(bitmap, 0, 0);
            canvas.Flush();

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Jpeg, Math.Clamp(quality, 1, 100));
            if (data is null)
            {
                throw new InvalidOperationException("無法建立 JPEG 圖片。");
            }

            EnsureOutputDirectory(outputPath);
            using var output = File.Open(outputPath, FileMode.Create, FileAccess.Write);
            data.SaveTo(output);
            return;
        }
        catch
        {
            ConvertImageToJpegWithMagick(sourcePath, outputPath, quality);
        }
    }

    private static void ConvertImageToJpegWithMagick(string sourcePath, string outputPath, int quality)
    {
        try
        {
            using var image = new MagickImage(sourcePath);
            image.AutoOrient();
            image.BackgroundColor = MagickColors.White;
            image.Alpha(AlphaAction.Remove);
            image.Format = MagickFormat.Jpeg;
            image.Quality = (uint)Math.Clamp(quality, 1, 100);

            EnsureOutputDirectory(outputPath);
            image.Write(outputPath);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"無法轉換此圖片格式。請手動安裝 ImageMagick 後再試。詳細資訊：{ex.Message}");
        }
    }

    private static void EnsureOutputDirectory(string outputPath)
    {
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}

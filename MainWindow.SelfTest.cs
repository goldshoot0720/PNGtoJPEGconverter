using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Platform;
using ImageMagick;
using SkiaSharp;

namespace PngToJpegConverter;

public partial class MainWindow
{
    // Exercise the installed app, including its embedded image and both native decoders.
    internal async Task RunSelfTestAsync()
    {
        var folder = Directory.CreateTempSubdirectory("Framepress-");
        try
        {
            var png = Path.Combine(folder.FullName, "測試 image.png");
            var tiff = Path.ChangeExtension(png, ".tiff");
            using (var input = AssetLoader.Open(new Uri("avares://PngToJpegConverter/Assets/Framepress.png")))
            using (var output = File.Create(png))
                input.CopyTo(output);
            using (var image = new MagickImage(png))
                image.Write(tiff, MagickFormat.Tiff);

            await AddLocalSourcesAsync(new[] { png, tiff });
            if (_sources.Count != 2 || !ConvertButton.IsEnabled)
                throw new InvalidOperationException($"Import failed: {StatusText.Text}");
            for (var i = 0; i < _sources.Count; i++)
            {
                SelectedFilesList.SelectedIndex = i;
                if (PreviewImage.Source is null)
                    throw new InvalidOperationException($"Preview failed: {_sources[i].DisplayName}");
            }

            await ConvertAllAsync();
            // Same basename also checks that the second conversion keeps the first JPEG.
            foreach (var name in new[] { "測試 image.jpg", "測試 image-1.jpg" })
            {
                var path = Path.Combine(folder.FullName, name);
                using var codec = SKCodec.Create(path);
                using var bitmap = SKBitmap.Decode(path);
                if (codec?.EncodedFormat != SKEncodedImageFormat.Jpeg ||
                    bitmap is not { Width: 256, Height: 256 } || bitmap.GetPixel(0, 0).Red < 245)
                    throw new InvalidDataException($"Unexpected JPEG: {name}. {StatusText.Text}");
            }
            Console.WriteLine("PNG and TIFF previews and both 256x256 JPEGs verified.");
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}

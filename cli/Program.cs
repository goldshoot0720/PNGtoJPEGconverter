using PngToJpegConverter;

Console.OutputEncoding = System.Text.Encoding.UTF8;
const string usage = """
    framepress [選項] <圖片或資料夾> ...
      -o, --output <資料夾>   預設存到各來源檔所在資料夾
      -q, --quality <1-100>  JPEG 品質，預設 100
      -r, --recursive        包含子資料夾
      -h, --help             顯示說明
      --                     後續參數全部視為路徑
    """;

var inputs = new List<string>();
string? output = null;
int quality = 100;
bool recursive = false;
for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "-h" or "--help":
            Console.WriteLine(usage);
            return 0;
        case "-r" or "--recursive":
            recursive = true;
            break;
        case "-q" or "--quality":
            if (++i >= args.Length || !int.TryParse(args[i], out quality) || quality is < 1 or > 100)
                return UsageError("品質必須是 1 到 100 的整數。");
            break;
        case "-o" or "--output":
            if (++i >= args.Length || string.IsNullOrWhiteSpace(args[i]) || args[i].StartsWith('-'))
                return UsageError("請指定輸出資料夾。");
            output = args[i];
            break;
        case "--":
            inputs.AddRange(args.Skip(i + 1));
            i = args.Length;
            break;
        default:
            if (args[i].StartsWith('-')) return UsageError($"未知選項 {args[i]}");
            inputs.Add(args[i]);
            break;
    }
}
if (inputs.Count == 0) return UsageError("請指定圖片或資料夾。");

var extensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    ".png", ".jpg", ".jpeg", ".webp", ".avif", ".bmp", ".gif", ".tif", ".tiff", ".heic", ".heif"
};
var options = new EnumerationOptions
{
    RecurseSubdirectories = recursive,
    AttributesToSkip = FileAttributes.ReparsePoint,
    IgnoreInaccessible = false
};
var files = new HashSet<string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
int failures = 0;
// Snapshot inputs before creating any JPEGs in the scanned directories.
foreach (var input in inputs)
{
    try
    {
        var path = Path.GetFullPath(input);
        if (Directory.Exists(path))
        {
            var matches = Directory.GetFiles(path, "*", options)
                .Where(file => extensions.Contains(Path.GetExtension(file))).Order(StringComparer.Ordinal).ToArray();
            if (matches.Length == 0) throw new IOException("找不到支援的圖片。");
            files.UnionWith(matches);
        }
        else if (File.Exists(path)) files.Add(path);
        else throw new IOException("找不到檔案或資料夾。");
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"{input} — {ex.Message}");
        failures++;
    }
}

foreach (var file in files)
{
    try
    {
        var directory = output ?? Path.GetDirectoryName(file)!;
        var temp = Path.Combine(directory, $".{Guid.NewGuid():N}.jpg");
        try
        {
            JpegConverter.ConvertImageToJpeg(file, temp, quality);
            var name = Path.GetFileNameWithoutExtension(file);
            for (int i = 0; ; i++)
            {
                var target = Path.Combine(directory, i == 0 ? $"{name}.jpg" : $"{name}-{i}.jpg");
                try
                {
                    File.Move(temp, target);
                    Console.WriteLine(target);
                    break;
                }
                catch (IOException) when (File.Exists(target) || Directory.Exists(target))
                {
                    // Retry with the next suffix without replacing an existing file.
                }
            }
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"{file} — {ex.Message}");
        failures++;
    }
}
return failures == 0 ? 0 : 1;

int UsageError(string message)
{
    Console.Error.WriteLine(message);
    Console.Error.WriteLine(usage);
    return 2;
}

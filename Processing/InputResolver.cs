namespace Borderize;

public static class InputResolver
{
    static readonly string[] SupportedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public static IEnumerable<string> Resolve(string input, bool recursive, string suffix)
    {
        var options = EnumerationOptionsFor(recursive);

        IEnumerable<string> files;

        if (Directory.Exists(input))
        {
            // Enumerate everything and filter in code: a "*.jpg" pattern is case-sensitive
            // on Linux and would silently skip camera files like IMG_0001.JPG.
            files = Directory.EnumerateFiles(input, "*", options).Where(IsSupported);
        }
        else if (input.Contains('*') || input.Contains('?'))
        {
            var dir = Path.GetDirectoryName(input);
            var pattern = Path.GetFileName(input);
            var baseDir = string.IsNullOrEmpty(dir) ? "." : dir;
            files = Directory.EnumerateFiles(baseDir, pattern, options).Where(IsSupported);
        }
        else
        {
            // Single named file: unlike directory/glob mode the user asked for this
            // specific file, so surface a clear error rather than silently dropping it.
            if (!File.Exists(input))
                throw new FileNotFoundException($"File not found: {input}", input);
            if (!IsSupported(input))
                throw new ArgumentException(
                    $"Unsupported file type '{Path.GetExtension(input)}'. Supported: {string.Join(", ", SupportedExtensions)}");
            files = [input];
        }

        return files.Where(f => !IsAlreadyBordered(f, suffix));
    }

    // Same semantics as the SearchOption overloads (Win32 wildcards, hidden files included,
    // inaccessible directories throw) except that names match case-insensitively on every OS.
    static EnumerationOptions EnumerationOptionsFor(bool recursive) => new()
    {
        RecurseSubdirectories = recursive,
        MatchCasing = MatchCasing.CaseInsensitive,
        MatchType = MatchType.Win32,
        AttributesToSkip = 0,
        IgnoreInaccessible = false,
    };

    static bool IsSupported(string path)
        => SupportedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant());

    static bool IsAlreadyBordered(string path, string suffix)
    {
        var nameWithoutExt = Path.GetFileNameWithoutExtension(path);
        return nameWithoutExt.EndsWith(suffix, StringComparison.OrdinalIgnoreCase);
    }
}

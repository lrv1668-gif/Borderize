# borderize

[![CI](https://github.com/lrv1668-gif/Borderize/actions/workflows/ci.yml/badge.svg)](https://github.com/lrv1668-gif/Borderize/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Borderize.svg)](https://www.nuget.org/packages/Borderize)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/lrv1668-gif/Borderize/blob/main/LICENSE)

A command-line tool that adds borders to photos. It's built for camera export workflows: point it at a folder or a glob pattern, and it writes bordered copies next to the originals.

```sh
dotnet tool install --global Borderize
borderize ./export/ --style polaroid
```

## Border styles

**Uniform** adds an equal border on all four sides, for a clean gallery-print look.

**Polaroid** adds a thin border on the top and sides and a thick one on the bottom, like a classic instant print.

**Aspect** pads the image, centered, to a target aspect ratio (1:1 by default), with at least the `--size` margin on every side. Use it for square or 4:5 social-media framing.

## Installation

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download) to install and run the tool.

### From NuGet (recommended)

Install the tool from [nuget.org](https://www.nuget.org/packages/Borderize):

```sh
dotnet tool install --global Borderize
```

To update to the latest version later:

```sh
dotnet tool update --global Borderize
```

> **Still on .NET 10?** Version 2.0 moved to .NET 11. The last release that runs on .NET 10 is 1.1.2:
>
> ```sh
> dotnet tool install --global Borderize --version 1.1.2
> ```

### From source

To install a local build, for example to test changes, clone the repo and run the install script. [CONTRIBUTING.md](https://github.com/lrv1668-gif/Borderize/blob/main/CONTRIBUTING.md) explains why the script is needed instead of plain `dotnet tool` commands.

```sh
git clone https://github.com/lrv1668-gif/Borderize.git
cd Borderize
./install-local.sh
```

### PATH setup

If your shell can't find `borderize` after you install it, add the .NET global tools folder to your `PATH`. For zsh (the macOS default):

```sh
echo 'export PATH="$PATH:$HOME/.dotnet/tools"' >> ~/.zprofile
```

For bash, add the same line to `~/.bashrc` or `~/.bash_profile`. On Windows, the .NET installer adds `%USERPROFILE%\.dotnet\tools` for you.

Restart your terminal so the change takes effect.

## Usage

```
borderize <input> [options]
```

`<input>` can be:
- A **single file**, like `./IMG_1234.jpg`
- A **folder**, like `./export/2024-japan/`, which processes every supported image in it
- A **glob pattern**, like `"./photos/*.jpg"`. Quote it so your shell passes the pattern through instead of expanding it. Wildcards (`*` and `?`) work only in the file-name part of the path.

Supported formats are `.jpg`, `.jpeg`, `.png`, and `.webp`.

Each output file gets a suffix added before its extension. It's written next to the original, or into `--output-dir` if you set one. The original file is never modified.

```
IMG_0042.jpg  →  IMG_0042-border.jpg
```

Run `borderize --help` to see every option, or `borderize --version` to check which version you have.

## Examples

```sh
# Polaroid border on a single photo
borderize ./IMG_1234.jpg --style polaroid

# Uniform border on every photo in a folder
borderize ./export/2024-japan/ --style uniform

# Only the files that match a pattern, with a custom suffix
borderize "./export/*.jpg" --style polaroid --suffix -x-border

# Preview what would be processed without writing anything
borderize ./photos/ --dry-run

# 80-pixel border in a custom hex color
borderize ./photos/ --size 80 --color "#F5F0EB"

# Include subfolders
borderize ./library/ --recursive --style polaroid

# Square padding for social media (1:1 is the default ratio)
borderize ./photos/ --style aspect

# 4:5 portrait padding
borderize ./photos/ --style aspect --aspect 4:5

# Process at most 4 files at a time on a large batch
borderize ./export/ --recursive --parallel 4

# Write the outputs to a separate folder
borderize ./photos/ --output-dir ./bordered
```

## Options

| Option | Default | Description |
|---|---|---|
| `--style` | `uniform` | Border style: `uniform`, `polaroid`, or `aspect`. |
| `--size` | `5%` | Border size in pixels (e.g. `80`) or as a percentage of the image's shorter side (e.g. `5%`). Sets the top, left, and right borders. For `aspect`, it's the minimum margin. |
| `--bottom` | — | Bottom border size, in the same format as `--size`. By default it's 3× `--size` for `polaroid` and equal to `--size` for `uniform`. Ignored for `aspect`. |
| `--aspect` | `1:1` | Target ratio for `--style aspect`, as `W:H` (e.g. `1:1`, `4:5`). Other styles ignore it and print a warning if you set it. |
| `--color` | `white` | Border color: `white`, `black`, or a hex value like `#F5F0EB`. |
| `--suffix` | `-border` | Text added to output file names before the extension. Can't be empty. |
| `--output-dir`, `-o` | — | Folder to write output files to. It's created if it doesn't exist. By default, each output goes next to its input file. |
| `--quality` | `95` | JPEG and WebP output quality, from 1 to 100. |
| `--recursive`, `-r` | off | Also search subfolders, when the input is a folder or a glob pattern. |
| `--parallel` | `0` | Maximum number of files to process at once. `0` means one per CPU core. Lower it (e.g. `4`) to limit memory use on very large batches. |
| `--dry-run` | off | List the files that would be processed and their output paths, without writing anything. |
| `--verbose`, `-v` | off | Print each file and its output path as it's processed. |

## Notes

- Files whose names already end with the suffix are skipped, so running borderize on the same folder again won't add a second border to your outputs.
- Each output keeps the format of its source file. PNG output is lossless, so `--quality` only affects JPEG and WebP.
- Percentage sizes scale with the image, so the same command works on full-resolution camera files and on smaller exports.
- Photos are rotated upright according to their EXIF orientation before the border is added, so portrait shots from a camera or phone aren't bordered sideways.
- `--output-dir` puts every output in one folder. With `--recursive`, files with the same name in different subfolders overwrite each other there.
- borderize exits with code `0` on success (including when no files match), and `1` if an option is invalid or any file fails to process. Failed files are reported on stderr, and the rest of the batch still runs.

## Contributing

To build, test, or release borderize, see [CONTRIBUTING.md](https://github.com/lrv1668-gif/Borderize/blob/main/CONTRIBUTING.md). Each version's changes are listed on the [Releases page](https://github.com/lrv1668-gif/Borderize/releases).

## License

[MIT](https://github.com/lrv1668-gif/Borderize/blob/main/LICENSE)

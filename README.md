# lines-to-json

A single-file C# utility that converts clipboard text lines into a JSON string array.

Showcases [**C# file-based programs**](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/file-based-programs). Map execution to a button on your keyboard to easily run the program when needed.

## Usage

Run directly from the source file:

```bash
dotnet run lines-to-json.cs
```


## Options

| Flag | Alias | Description |
| :--- | :--- | :--- |
| `--minify` | `-m` | Output minified JSON (default is indented). |
| `--trim` | `-t` | Trim whitespace from start/end of each line. |

## Example

Clipboard Input:

```
Item 1
Item 2
```

Clipboard Output:
```
[
  "Item 1",
  "Item 2"
]
```

_Note: To prevent accidental re-processing, the script will exit immediately if the clipboard already contains a valid JSON array._
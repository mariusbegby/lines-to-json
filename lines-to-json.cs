#!/usr/bin/env dotnet run
#:package TextCopy@*

using TextCopy;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata; 
using System.Text.Encodings.Web;
using System.Linq;

// 0. Parse Arguments
string[] minifyAliases = ["-minify", "--minify", "-m"];
string[] trimAliases = ["-trim", "--trim", "-t"];
bool shouldMinify = args.Any(arg => minifyAliases.Contains(arg, StringComparer.OrdinalIgnoreCase));
bool shouldTrim = args.Any(arg => trimAliases.Contains(arg, StringComparer.OrdinalIgnoreCase));

// 1. Get Content to convert to JSON
string? rawText = ClipboardService.GetText();
if (string.IsNullOrWhiteSpace(rawText))
{
    return;
}

// 2. Guard: Check if already valid JSON Array so multiple runs doesn't fuck up the output
try 
{
    var trimmed = rawText.Trim();
    if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
    {
        using var doc = JsonDocument.Parse(trimmed);
        if (doc.RootElement.ValueKind == JsonValueKind.Array)
        {
            return;
        }
    }
}
catch (JsonException)
{
    // Not valid JSON, proceed normally
}

// 3. Process Lines
var lines = rawText
    .Replace("\r\n", "\n")
    .TrimEnd('\n') // Remove trailing newline of the whole block to avoid empty last element
    .Split('\n');

if (shouldTrim)
{
    for (int i = 0; i < lines.Length; i++)
    {
        lines[i] = lines[i].Trim();
    }
}

// 4. Serialize to JSON
var options = new JsonSerializerOptions 
{ 
    WriteIndented = !shouldMinify,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    TypeInfoResolver = new DefaultJsonTypeInfoResolver()
};

string jsonOutput = JsonSerializer.Serialize(lines, options);

// 5. Set back to Clipboard
ClipboardService.SetText(jsonOutput);
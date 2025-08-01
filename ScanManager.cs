using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace VirusTrackerUI
{
    public static class ScanManager
    {
        private static string[] keywords = Array.Empty<string>();
        private static readonly string outputPath = "output.json";

        public static async Task LoadKeywordsAsync()
        {
            try
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "KeyCode.json");

                if (!File.Exists(filePath))
                {
                    Console.Write("Missing File", "KeyCode.json not found in the project directory.");
                    keywords = Array.Empty<string>();
                    return;
                }

                var json = await File.ReadAllTextAsync(filePath);
                var loadedKeywords = JsonSerializer.Deserialize<string[]>(json);

                if (loadedKeywords != null)
                {
                    keywords = loadedKeywords
                        .Where(k => !string.IsNullOrWhiteSpace(k))
                        .Select(k => k.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToArray();
                }
            }
            catch (Exception ex)
            {
                Console.Write("Keyword Loading Failed", $"An error occurred while loading keywords:\n\n{ex.Message}");
                keywords = Array.Empty<string>();
            }
        }

        public static string[] GetKeywords()
        {
            return keywords;
        }

        public static async Task<string> ScanFileAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.Write("Scan Failed", "The file was not found.");
                    return "File not found.";
                }

                string content = await File.ReadAllTextAsync(filePath);

                List<string> matchedKeywords = keywords
                    .Where(k => content.Contains(k, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                string status = matchedKeywords.Any() ? "Malformed" : "Safe";

                var data = new Dictionary<string, object>
                {
                    { "name", Path.GetFileName(filePath) },
                    { "location", filePath },
                    { "status", status }
                };

                if (status == "Malformed")
                    data["evidence"] = matchedKeywords;

                await AppendOrUpdateJsonAsync(data);

                string msg = status == "Malformed"
                    ? $"Scan complete. Malicious content detected.\n\nKeywords: {string.Join(", ", matchedKeywords)}"
                    : "Scan complete. File is safe.";

                
                return status;
            }
            catch (Exception ex)
            {
                Console.Write("Scan Error", $"An error occurred during scanning:\n\n{ex.Message}");
                return "Error during scan.";
            }
        }

        private static async Task AppendOrUpdateJsonAsync(Dictionary<string, object> newEntry)
        {
            try
            {
                List<Dictionary<string, object>> entries = new();

                if (File.Exists(outputPath))
                {
                    string json = await File.ReadAllTextAsync(outputPath);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        try
                        {
                            entries = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json) ?? new();
                        }
                        catch
                        {
                            entries = new();
                        }
                    }
                }

                string targetLocation = newEntry["location"].ToString();
                entries.RemoveAll(e => e.ContainsKey("location") && e["location"].ToString() == targetLocation);
                entries.Add(newEntry);

                string outputJson = JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(outputPath, outputJson);
            }
            catch
            {
                // Safe fail
            }
        }
    }
}

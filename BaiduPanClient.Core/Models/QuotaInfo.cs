using System.Text.Json.Serialization;

namespace BaiduPanClient.Core.Models;

public class QuotaInfo
{
    [JsonPropertyName("total")]
    public long Total { get; set; }

    [JsonPropertyName("used")]
    public long Used { get; set; }

    [JsonPropertyName("free")]
    public long Free { get; set; }

    [JsonPropertyName("expire")]
    public bool Expire { get; set; }

    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    public double UsedPercent => Total > 0 ? (double)Used / Total * 100 : 0;

    public string TotalDisplay => FormatBytes(Total);
    public string UsedDisplay => FormatBytes(Used);
    public string FreeDisplay => FormatBytes(Free);

    private static string FormatBytes(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = bytes;
        int unit = 0;
        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }
        return $"{value:F2} {units[unit]}";
    }
}

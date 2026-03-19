using System.Text.Json.Serialization;

namespace BaiduPanClient.Core.Models;

public class FileItem
{
    [JsonPropertyName("fs_id")]
    public ulong FsId { get; set; }

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("server_filename")]
    public string ServerFilename { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public long Size { get; set; }

    [JsonPropertyName("server_mtime")]
    public long ServerMtime { get; set; }

    [JsonPropertyName("server_ctime")]
    public long ServerCtime { get; set; }

    [JsonPropertyName("local_mtime")]
    public long LocalMtime { get; set; }

    [JsonPropertyName("local_ctime")]
    public long LocalCtime { get; set; }

    [JsonPropertyName("isdir")]
    public int IsDir { get; set; }

    [JsonPropertyName("category")]
    public int Category { get; set; }

    [JsonPropertyName("md5")]
    public string Md5 { get; set; } = string.Empty;

    [JsonPropertyName("thumbs")]
    public Dictionary<string, string>? Thumbs { get; set; }

    [JsonPropertyName("dir_empty")]
    public int DirEmpty { get; set; }

    public bool IsDirectory => IsDir == 1;

    public string SizeDisplay => IsDirectory
        ? "--"
        : FormatBytes(Size);

    public DateTime ModifiedTime => DateTimeOffset.FromUnixTimeSeconds(ServerMtime).LocalDateTime;

    public string CategoryDisplay => Category switch
    {
        1 => "视频",
        2 => "音频",
        3 => "图片",
        4 => "文档",
        5 => "应用",
        6 => "其他",
        7 => "种子",
        _ => IsDirectory ? "文件夹" : "文件"
    };

    public string FileIcon => IsDirectory
        ? "folder"
        : Category switch
        {
            1 => "video_file",
            2 => "audio_file",
            3 => "image",
            4 => "description",
            5 => "apps",
            7 => "archive",
            _ => "insert_drive_file"
        };

    public string? ThumbUrl => Thumbs?.TryGetValue("url1", out var url) == true ? url : null;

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

public class FileListResponse
{
    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    [JsonPropertyName("list")]
    public List<FileItem> List { get; set; } = [];

    [JsonPropertyName("has_more")]
    public int HasMore { get; set; }

    [JsonPropertyName("cursor")]
    public long Cursor { get; set; }
}

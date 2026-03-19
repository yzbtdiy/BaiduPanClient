using System.Text.Json.Serialization;

namespace BaiduPanClient.Core.Models;

public class ApiResponse<T>
{
    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    [JsonPropertyName("errmsg")]
    public string Errmsg { get; set; } = string.Empty;

    [JsonPropertyName("request_id")]
    public long RequestId { get; set; }

    public bool IsSuccess => Errno == 0;
}

public class CreateFileResponse
{
    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    [JsonPropertyName("fs_id")]
    public ulong FsId { get; set; }

    [JsonPropertyName("md5")]
    public string Md5 { get; set; } = string.Empty;

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public long Size { get; set; }

    [JsonPropertyName("ctime")]
    public long Ctime { get; set; }

    [JsonPropertyName("mtime")]
    public long Mtime { get; set; }

    [JsonPropertyName("isdir")]
    public int IsDir { get; set; }

    [JsonPropertyName("server_filename")]
    public string ServerFilename { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public int Category { get; set; }

    public bool IsSuccess => Errno == 0;
}

public class PrecreateResponse
{
    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    [JsonPropertyName("uploadid")]
    public string UploadId { get; set; } = string.Empty;

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("block_list")]
    public List<int> BlockList { get; set; } = [];

    [JsonPropertyName("return_type")]
    public int ReturnType { get; set; }

    public bool IsSuccess => Errno == 0;
}

public class FileMetasResponse
{
    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    [JsonPropertyName("list")]
    public List<FileMeta> List { get; set; } = [];

    public bool IsSuccess => Errno == 0;
}

public class FileMeta
{
    [JsonPropertyName("fs_id")]
    public ulong FsId { get; set; }

    [JsonPropertyName("filename")]
    public string Filename { get; set; } = string.Empty;

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public long Size { get; set; }

    [JsonPropertyName("dlink")]
    public string Dlink { get; set; } = string.Empty;

    [JsonPropertyName("isdir")]
    public int IsDir { get; set; }

    [JsonPropertyName("category")]
    public int Category { get; set; }

    [JsonPropertyName("thumbs")]
    public Dictionary<string, string>? Thumbs { get; set; }

    [JsonPropertyName("duration")]
    public int? Duration { get; set; }
}

public class FileManagerResponse
{
    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    [JsonPropertyName("info")]
    public List<FileManagerInfo>? Info { get; set; }

    [JsonPropertyName("taskid")]
    public long? TaskId { get; set; }

    public bool IsSuccess => Errno == 0;
}

public class FileManagerInfo
{
    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;
}

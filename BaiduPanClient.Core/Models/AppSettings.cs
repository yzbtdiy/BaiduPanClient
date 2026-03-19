namespace BaiduPanClient.Core.Models;

public class AppSettings
{
    public string AppId { get; set; } = string.Empty;
    public string AppKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string AppName { get; set; } = "BaiduPanClient";
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime TokenExpireTime { get; set; }
    public string DefaultDownloadPath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BaiduPanDownloads");
    public string DefaultUploadPath { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

    public bool IsTokenValid => !string.IsNullOrEmpty(AccessToken) && TokenExpireTime > DateTime.Now;

    /// <summary>
    /// 应用目录前缀，上传文件只能在此目录下 /apps/{appname}/
    /// </summary>
    public string AppDirectory => $"/apps/{AppName}";
}

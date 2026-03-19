using System.Text.Json.Serialization;

namespace BaiduPanClient.Core.Models;

public class UserInfo
{
    [JsonPropertyName("baidu_name")]
    public string BaiduName { get; set; } = string.Empty;

    [JsonPropertyName("netdisk_name")]
    public string NetdiskName { get; set; } = string.Empty;

    [JsonPropertyName("avatar_url")]
    public string AvatarUrl { get; set; } = string.Empty;

    [JsonPropertyName("vip_type")]
    public int VipType { get; set; }

    [JsonPropertyName("uk")]
    public long Uk { get; set; }

    [JsonPropertyName("errno")]
    public int Errno { get; set; }

    [JsonPropertyName("errmsg")]
    public string Errmsg { get; set; } = string.Empty;

    public string VipTypeDisplay => VipType switch
    {
        0 => "普通用户",
        1 => "VIP会员",
        2 => "SVIP超级会员",
        _ => "未知"
    };
}

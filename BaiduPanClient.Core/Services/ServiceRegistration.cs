using BaiduPanClient.Core.Models;
using Microsoft.Extensions.DependencyInjection;

namespace BaiduPanClient.Core.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddBaiduPanServices(this IServiceCollection services, AppSettings settings)
    {
        services.AddSingleton(settings);

        services.AddHttpClient<IBaiduPanService, BaiduPanService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddHttpClient<IUploadService, UploadService>(client =>
        {
            client.Timeout = TimeSpan.FromHours(2);
        });

        services.AddHttpClient<IDownloadService, DownloadService>(client =>
        {
            client.Timeout = TimeSpan.FromHours(2);
            // Must be in DefaultRequestHeaders so the header is preserved after 302 redirect.
            // Per-request headers are NOT copied when HttpClientHandler follows redirects.
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "pan.baidu.com");
        });

        services.AddSingleton<ITransferManager, TransferManager>();

        return services;
    }
}

using ArchiSteamFarm.Plugins.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ASFAchievementManager;

public sealed partial class ASFAchievementManager : IWebServiceProvider, IWebInterface {
    public string WebPath => "/ASFAchievementManager";
    public void OnConfiguringServices(IServiceCollection services) => services.AddSingleton(this);

    public void OnConfiguringEndpoints(IApplicationBuilder app) {
        app.Use(async (context, next) => {
            if (context.Request.Path.Equals(WebPath) || context.Request.Path.Equals(WebPath + "/")) {
                context.Response.Redirect(context.Request.PathBase + WebPath + "/index.html");
                return;
            }
            if (context.Request.Path.StartsWithSegments(WebPath))
                context.Response.Headers.CacheControl = "no-cache";
            if (context.Request.Path.StartsWithSegments(ManagerController.Root))
                context.Response.Headers.CacheControl = "no-store";
            await next(context);
        });
    }

    internal void LogIpc(Exception e) => warn($"{Name} IPC: {e.GetType().Name}");
}

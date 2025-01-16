using Microsoft.AspNetCore.Components.Server;
using Microsoft.Extensions.DependencyInjection;

namespace StudentUI.Utils
{

    public class PrerenderingState
    {
        public bool IsPrerendering { get; set; }
    }

    public static class PrerenderingStateExtensions
    {
        public static IServiceCollection AddPrerenderingState(this IServiceCollection services)
        {
            services.AddScoped<PrerenderingState>();
            services.AddScoped(provider =>
            {
                var prerenderingState = provider.GetRequiredService<PrerenderingState>();
                prerenderingState.IsPrerendering = provider.GetService<IHttpContextAccessor>()?.HttpContext?.Request.Headers.ContainsKey("Authorization") == true;
                return prerenderingState;
            });
            return services;
        }
    }
}

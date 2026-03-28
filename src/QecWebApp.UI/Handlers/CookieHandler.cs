using System.Net.Http.Headers;

namespace QecWebApp.UI.Handlers;

public class CookieHandler(IHttpContextAccessor accessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Tell the browser (WASM mode) to save the cookie
        request.Options.Set(new HttpRequestOptionsKey<string>("WebAssemblyHttpMessageHandler.BrowserRequestCredentials"), "include");

        // Handle Server-side (SSR)
        var context = accessor.HttpContext;
        if (context != null && context.Request.Cookies.TryGetValue("AuthToken", out var token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
namespace MealsOnWheels.SPA.Middlewares
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {            
            ////COMMENTED OUT FOR NOW AND CHANGE IT FOR PRODUCTION SERVER
            //// TODO: CHECK THIS HEADER AND UPDATED ACCORDINGLY THAT IT DOESN'T BREAK THE APPLICATION
            ////       context.Response.Headers.Append("Content-Security-Policy",
            ////    "default-src 'self'; " +
            ////    "script-src 'self' 'unsafe-inline' https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://localhost:44320; " +
            ////    "script-src-elem 'self' 'unsafe-inline' https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://localhost:44320; " +
            ////    "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdn.jsdelivr.net https://unpkg.com; " +
            ////    "style-src-elem 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdn.jsdelivr.net https://unpkg.com; " +
            ////    "font-src 'self' https://fonts.gstatic.com https://cdn.jsdelivr.net https://unpkg.com; " +
            ////    "connect-src 'self' wss://localhost:44320 wss://localhost:44372 wss://localhost:50579 http://localhost:50579 https://localhost:50579; " + // WebSockets & BrowserLink
            ////    "img-src 'self' data: blob:; " + // Allow data URIs & Blobs for images
            ////    "frame-ancestors 'none'; " +  // Stronger clickjacking prevention
            ////    "child-src 'self'; " +
            ////    "worker-src 'self' blob:; " + // Allow Web Workers
            ////    "media-src 'self'; " +
            ////    "object-src 'none';"
            ////);
            
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Remove("X-Powered-By");
                return Task.CompletedTask;
            });
            context.Response.Headers.Append("X-Frame-Options", "DENY");
            context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
            context.Response.Headers.Append("Referrer-Policy", "no-referrer");
            context.Response.Headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
            context.Response.Headers.Append("Server", "unknown");
            context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
            context.Response.Headers.Append("X-AspNet-Version", "delete");
            context.Response.Headers.Remove("X-Powered-By");
            context.Response.Headers.Remove("X-AspNet-Version");
            context.Response.Headers.Append("Cache-Control", "no-cache, no-store, must-revalidate, private");
            context.Response.Headers.Append("Pragma", "no-cache");
            context.Response.Headers.Append("Expires", "-1");
            context.Response.Headers.Append("Permissions-Policy", "geolocation=(), camera=(), microphone=()");

            await _next(context);
        }
    }
}
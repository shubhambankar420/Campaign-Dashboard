namespace AdCampaignDashboard.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string API_KEY_HEADER = "X-API-KEY";
        private const string VALID_API_KEY = "Ad-Api-Key-123";

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {

            if (context.Request.Path.StartsWithSegments("/api/campaigns") 
                && context.Request.Method == "POST"
                && context.Request.Path.Value.Contains("/status"))
            {
                if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsJsonAsync(new { error = "API Key is missing" });
                    return;
                }

                if (!VALID_API_KEY.Equals(extractedApiKey))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsJsonAsync(new { error = "Invalid API Key" });
                    return;
                }
            }

            await _next(context);
        }
    }
}

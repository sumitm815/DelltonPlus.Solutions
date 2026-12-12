using System.Threading.RateLimiting;
using DelltonPlus.Solutions.Website.Components;
using DelltonPlus.Solutions.Website.Services;

var builder = WebApplication.CreateBuilder(args);

// The public website is rendered on the server as static HTML. No interactive circuit, login or database is needed.
builder.Services.AddRazorComponents();

// The contact form is passed to the central Auth API, which stores the enquiry and mails it to support.
builder.Services.AddHttpClient<EnquiryClient>(client =>
{
    if (Uri.TryCreate(builder.Configuration["Enquiry:ApiBaseUrl"]?.TrimEnd('/') + "/", UriKind.Absolute, out var address)
        && address.Scheme is "http" or "https") client.BaseAddress = address;
    client.Timeout = TimeSpan.FromSeconds(15);
});

// Sending the form is limited per visitor; reading pages is not.
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        HttpMethods.IsPost(context.Request.Method)
            ? RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(10), QueueLimit = 0 })
            : RateLimitPartition.GetNoLimiter("read"));
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (rejected, ct) =>
    {
        rejected.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await rejected.HttpContext.Response.WriteAsync("Too many messages. Please wait a few minutes and try again, or email us.", ct);
    };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRateLimiter();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>();

app.Run();

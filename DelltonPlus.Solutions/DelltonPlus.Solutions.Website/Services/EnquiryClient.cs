using System.Net;
using System.Text.Json;

namespace DelltonPlus.Solutions.Website.Services;

/// <summary>The body of POST api/public/enquiry on the central DelltonPlus.Auth API.</summary>
public sealed record EnquiryRequest
{
    public string? FullName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Company { get; init; }
    public string? ServiceInterest { get; init; }
    public string? Message { get; init; }
    /// <summary>A field no person sees: filled only by programs.</summary>
    public string? Website { get; init; }
    public DateTime? FormStartedAtUtc { get; init; }
    public string? Source { get; init; }
}

/// <summary>
/// Sends the contact form to the central enquiry endpoint, which stores it and mails support. Never throws to the page;
/// the returned message is safe to show.
/// </summary>
public sealed class EnquiryClient(HttpClient http, ILogger<EnquiryClient> log)
{
    public const string Unavailable = "We could not send your message just now. Please try again in a few minutes or email it to us.";

    private sealed record Reply(bool Success, string? Message);

    public async Task<(bool Sent, string Message)> SubmitAsync(EnquiryRequest request, string? visitorIp, CancellationToken ct = default)
    {
        if (http.BaseAddress is null)
        {
            log.LogError("Enquiry:ApiBaseUrl is not set; an enquiry could not be sent.");
            return (false, Unavailable);
        }
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, "api/public/enquiry") { Content = JsonContent.Create(request) };
            if (!string.IsNullOrEmpty(visitorIp)) message.Headers.TryAddWithoutValidation("X-Forwarded-For", visitorIp);
            using var response = await http.SendAsync(message, ct);
            if (response.StatusCode == HttpStatusCode.TooManyRequests) return (false, "Too many messages. Please wait a few minutes and try again.");

            Reply? reply = null;
            try { reply = await response.Content.ReadFromJsonAsync<Reply>(ct); }
            catch (Exception ex) when (ex is JsonException or NotSupportedException) { }
            if (response.IsSuccessStatusCode && reply is { Success: true }) return (true, reply.Message ?? "Thank you.");

            log.LogWarning("Enquiry refused with status {Status}.", (int)response.StatusCode);
            return (false, (int)response.StatusCode is 400 or 409 && !string.IsNullOrWhiteSpace(reply?.Message) ? reply.Message : Unavailable);
        }
        catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            log.LogError(ex, "The enquiry service could not be reached.");
            return (false, Unavailable);
        }
    }
}

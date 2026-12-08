using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace LiPi.FuncHelper.Middleware;

/// <summary>
/// Centralised resilience configuration for all outbound HTTP clients.
/// Wraps <see cref="HttpClientBuilderExtensions.AddStandardResilienceHandler"/>
/// with project-wide defaults so every client shares the same retry, circuit-breaker,
/// and timeout behaviour without duplicating configuration at each registration site.
///
/// Overrides applied on top of the standard resilience handler defaults:
/// <list type="bullet">
///   <item><description>
///     <b>Retry — MaxRetryAttempts: 5</b> (default 3).
///   </description></item>
///   <item><description>
///     <b>Attempt timeout: 60 s</b> (default 10 s).
///   </description></item>
///   <item><description>
///     <b>Total request timeout: 3 min</b> (default 30 s).
///   </description></item>
///   <item><description>
///     <b>Circuit breaker — FailureRatio: 0.2</b> (default 0.1).
///   </description></item>
///   <item><description>
///     <b>Circuit breaker — MinimumThroughput: 20</b> (default 100).
///   </description></item>
/// </list>
/// </summary>
public static class HttpResilienceExtensions
{
    public static IHttpStandardResiliencePipelineBuilder AddLiPiResilienceHandler(
        this IHttpClientBuilder builder)
    {
        return builder.AddStandardResilienceHandler(options =>
        {
            // ── Retry ────────────────────────────────────────────────
            options.Retry.MaxRetryAttempts = 5;

            // ── Attempt timeout ──────────────────────────────────────
            options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(60);

            // ── Total request timeout ────────────────────────────────
            options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(3);

            // ── Circuit breaker ──────────────────────────────────────
            options.CircuitBreaker.FailureRatio = 0.2;
            options.CircuitBreaker.MinimumThroughput = 20;
            options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(120);
            options.CircuitBreaker.BreakDuration = TimeSpan.FromSeconds(5);
        });
    }
}
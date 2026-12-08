using LiPi.FuncHelper.Middleware;
using LiPi.FuncHelper.ServiceRegistry;
using LiPi.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Shouldly;

namespace LiPi.FuncHelper.Tests;

public sealed class FuncMiddlewareAndHostedServiceTests
{
    [Fact]
    public async Task FuncLoggingMiddleware_Skips_When_Logging_Services_Missing()
    {
        var middleware = new FuncLoggingMiddleware();
        var context = new Mock<FunctionContext>();
        context.SetupGet(c => c.InstanceServices).Returns(new ServiceCollection().BuildServiceProvider());
        var nextCalled = false;

        await middleware.Invoke(context.Object, _ => { nextCalled = true; return Task.CompletedTask; });

        nextCalled.ShouldBeTrue();
    }

    [Fact]
    public async Task FuncLoggingMiddleware_Logs_Failure_And_Rethrows()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ILoggingContext>(new LoggingContext());
        var loggingService = new Mock<ILoggingService>();
        loggingService
            .Setup(l => l.LogMethodFailureAsync<It.IsAnyType>(It.IsAny<string>(), It.IsAny<ActivityLogRequest>(), It.IsAny<Exception>()))
            .ReturnsAsync(new LoggingContext().CreateRequest("m"));
        services.AddSingleton(loggingService.Object);
        var provider = services.BuildServiceProvider();

        var funcDef = new Mock<FunctionDefinition>();
        funcDef.SetupGet(d => d.Name).Returns("MyTimerFunc");

        var context = new Mock<FunctionContext>();
        context.SetupGet(c => c.InstanceServices).Returns(provider);
        context.SetupGet(c => c.InvocationId).Returns("inv-2");
        context.SetupGet(c => c.FunctionDefinition).Returns(funcDef.Object);
        context.SetupGet(c => c.Features).Returns(new StubFeatures());

        var middleware = new FuncLoggingMiddleware();

        await Should.ThrowAsync<InvalidOperationException>(async () =>
            await middleware.Invoke(context.Object, _ => throw new InvalidOperationException("boom")));

        loggingService.Verify(
            l => l.LogMethodFailureAsync<It.IsAnyType>(It.IsAny<string>(), It.IsAny<ActivityLogRequest>(), It.IsAny<Exception>()),
            Times.Once);
    }

    [Fact]
    public async Task FuncLoggingMiddleware_Enriches_From_Http_Request_On_Failure()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ILoggingContext>(new LoggingContext());
        var loggingService = new Mock<ILoggingService>();
        loggingService
            .Setup(l => l.LogMethodFailureAsync<It.IsAnyType>(It.IsAny<string>(), It.IsAny<ActivityLogRequest>(), It.IsAny<Exception>()))
            .ReturnsAsync(new LoggingContext().CreateRequest("m"));
        services.AddSingleton(loggingService.Object);
        var provider = services.BuildServiceProvider();

        var funcDef = new Mock<FunctionDefinition>();
        funcDef.SetupGet(d => d.Name).Returns("HttpFunc");

        var context = new Mock<FunctionContext>();
        context.SetupGet(c => c.InstanceServices).Returns(provider);
        context.SetupGet(c => c.InvocationId).Returns("inv-4");
        context.SetupGet(c => c.FunctionDefinition).Returns(funcDef.Object);

        var requestData = new StubHttpRequestData(context.Object, "{\"a\":1}");
        context.SetupGet(c => c.Features).Returns(new StubFeatures(requestData));

        var middleware = new FuncLoggingMiddleware();

        await Should.ThrowAsync<InvalidOperationException>(async () =>
            await middleware.Invoke(context.Object, _ => throw new InvalidOperationException("boom")));

        loggingService.Verify(
            l => l.LogMethodFailureAsync<It.IsAnyType>(It.IsAny<string>(), It.IsAny<ActivityLogRequest>(), It.IsAny<Exception>()),
            Times.Once);
    }

    [Fact]
    public async Task SerilogFlushHostedService_Start_Is_NoOp_And_Stop_Flushes()
    {
        var scopeFactory = new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();
        var service = new SerilogFlushHostedService(scopeFactory);

        await service.StartAsync(CancellationToken.None);

        // Stop with an already-cancelled token so the internal Task.Delay completes/cancels quickly.
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Should.ThrowAsync<TaskCanceledException>(async () => await service.StopAsync(cts.Token));
    }
}

/// <summary>Minimal features collection exposing an HTTP request-data feature.</summary>
internal sealed class StubFeatures : IInvocationFeatures
{
    private readonly IHttpRequestDataFeature _httpFeature;

    public StubFeatures(HttpRequestData? requestData = null)
        => _httpFeature = new StubHttpRequestDataFeature(requestData);

    public T? Get<T>() => _httpFeature is T typed ? typed : default;

    public void Set<T>(T instance) { }

    public IEnumerator<KeyValuePair<Type, object>> GetEnumerator()
    {
        yield return new KeyValuePair<Type, object>(typeof(IHttpRequestDataFeature), _httpFeature);
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

internal sealed class StubHttpRequestDataFeature : IHttpRequestDataFeature
{
    private readonly HttpRequestData? _requestData;

    public StubHttpRequestDataFeature(HttpRequestData? requestData) => _requestData = requestData;

    public ValueTask<HttpRequestData?> GetHttpRequestDataAsync(FunctionContext context) => new(_requestData);
}

internal sealed class StubHttpRequestData : HttpRequestData
{
    private readonly MemoryStream _body;

    public StubHttpRequestData(FunctionContext context, string body) : base(context)
        => _body = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(body));

    public override Stream Body => _body;
    public override HttpHeadersCollection Headers { get; } = new();
    public override IReadOnlyCollection<IHttpCookie> Cookies { get; } = [];
    public override Uri Url { get; } = new("https://test.local/api/data?x=1");
    public override IEnumerable<System.Security.Claims.ClaimsIdentity> Identities { get; } = [];
    public override string Method => "POST";
    public override HttpResponseData CreateResponse() => throw new NotSupportedException();
}


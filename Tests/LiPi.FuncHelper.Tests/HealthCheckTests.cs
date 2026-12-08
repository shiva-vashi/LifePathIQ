using Azure;
using Azure.Data.Tables;
using LiPi.Config.Configs;
using LiPi.FuncHelper.ServiceRegistry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Moq;
using Shouldly;

namespace LiPi.FuncHelper.Tests;

public sealed class HealthCheckTests
{
    private static IServiceProvider EmptyProvider() => new ServiceCollection().BuildServiceProvider();

    private static IConfiguration EmptyConfig() =>
        new ConfigurationBuilder().AddInMemoryCollection().Build();

    [Fact]
    public async Task AzureBlobStorageHealthCheck_Degraded_When_Client_Missing()
    {
        var check = new AzureBlobStorageHealthCheck(EmptyProvider(), EmptyConfig());

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        result.Status.ShouldBe(HealthStatus.Degraded);
        result.Description.ShouldContain("not registered");
    }

    [Fact]
    public async Task AzureTableStorageHealthCheck_Degraded_When_Client_Missing()
    {
        var check = new AzureTableStorageHealthCheck(EmptyProvider());

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        result.Status.ShouldBe(HealthStatus.Degraded);
        result.Description.ShouldContain("not registered");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task AzureTableStorageHealthCheck_Healthy_When_Table_Can_Be_Read(int rowCount)
    {
        var rows = Enumerable.Range(0, rowCount).Select(i => new TableEntity("2.47", $"row-{i}")).ToList();
        var (check, table, service) = CreateTableCheck(table => table
            .Setup(t => t.QueryAsync<TableEntity>(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Returns(ToPageable(rows)));

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        result.Status.ShouldBe(HealthStatus.Healthy);
        service.Verify(s => s.GetTableClient(AppConstants.GitaCommentTableName), Times.Once);
        table.Verify(t => t.QueryAsync<TableEntity>((string?)null, 1, It.Is<IEnumerable<string>>(s => s.Single() == "PartitionKey"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AzureTableStorageHealthCheck_Does_Not_Read_Account_Properties()
    {
        var (check, _, service) = CreateTableCheck(table => table
            .Setup(t => t.QueryAsync<TableEntity>(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Returns(ToPageable([])));

        await check.CheckHealthAsync(new HealthCheckContext());

        // Reading service properties needs account-level rights the app's data role doesn't grant.
        service.Verify(s => s.GetPropertiesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AzureTableStorageHealthCheck_Healthy_When_Table_Does_Not_Exist_Yet()
    {
        var (check, _, _) = CreateTableCheck(table => table
            .Setup(t => t.QueryAsync<TableEntity>(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Returns(ThrowingPageable(new RequestFailedException(404, "Table not found"))));

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        result.Status.ShouldBe(HealthStatus.Healthy);
        result.Description.ShouldNotBeNull();
        result.Description.ShouldContain("doesn't exist yet");
    }

    [Theory]
    [InlineData(403)]
    [InlineData(500)]
    public async Task AzureTableStorageHealthCheck_Unhealthy_When_Read_Fails(int status)
    {
        var failure = new RequestFailedException(status, "Request failed");
        var (check, _, _) = CreateTableCheck(table => table
            .Setup(t => t.QueryAsync<TableEntity>(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Returns(ThrowingPageable(failure)));

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        result.Status.ShouldBe(HealthStatus.Unhealthy);
        result.Exception.ShouldBeSameAs(failure);
    }

    private static (AzureTableStorageHealthCheck Check, Mock<TableClient> Table, Mock<TableServiceClient> Service) CreateTableCheck(
        Action<Mock<TableClient>> setupTable)
    {
        var table = new Mock<TableClient>();
        setupTable(table);

        var service = new Mock<TableServiceClient>();
        service.Setup(s => s.GetTableClient(It.IsAny<string>())).Returns(table.Object);

        var provider = new ServiceCollection().AddSingleton(service.Object).BuildServiceProvider();
        return (new AzureTableStorageHealthCheck(provider), table, service);
    }

    private static AsyncPageable<TableEntity> ToPageable(IReadOnlyList<TableEntity> rows)
    {
        var page = Page<TableEntity>.FromValues(rows, continuationToken: null, Mock.Of<Response>());
        return AsyncPageable<TableEntity>.FromPages([page]);
    }

    private static AsyncPageable<TableEntity> ThrowingPageable(Exception exception)
    {
        var pageable = new Mock<AsyncPageable<TableEntity>>();
        pageable.Setup(p => p.AsPages(It.IsAny<string>(), It.IsAny<int?>())).Throws(exception);
        return pageable.Object;
    }
}

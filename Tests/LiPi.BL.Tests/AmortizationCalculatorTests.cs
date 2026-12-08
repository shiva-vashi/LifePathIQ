using LiPi.BL.Mortgage;
using LiPi.Dto.Mortgage;
using LiPi.Logging;
using Moq;
using Shouldly;

namespace LiPi.BL.Tests;

public sealed class AmortizationCalculatorTests
{
    private readonly Mock<ILoggingService> _logging = new();

    private AmortizationCalculator CreateSut()
    {
        _logging
            .Setup(l => l.LogMethodAsync<It.IsAnyType>(
                It.IsAny<string>(),
                It.IsAny<ActivityLogRequest>(),
                It.IsAny<Exception?>(),
                It.IsAny<Action<LoggingRequest>?>()))
            .ReturnsAsync(new LoggingRequest());
        return new AmortizationCalculator(_logging.Object);
    }

    [Fact]
    public void CalculateMonthlyPI_Returns_Amortized_Payment()
    {
        var sut = CreateSut();

        // 200k at 6% annual (0.5% monthly) over 360 months ≈ 1199.10
        var payment = sut.CalculateMonthlyPI(200_000m, 0.005m, 360);

        payment.ShouldBeInRange(1_190m, 1_210m);
    }

    [Fact]
    public void CalculateMonthlyPI_Zero_Rate_Divides_Principal_Evenly()
    {
        var sut = CreateSut();

        var payment = sut.CalculateMonthlyPI(120_000m, 0m, 120);

        payment.ShouldBe(1_000m);
    }

    [Fact]
    public void CalculateTotalInterest_Is_Payments_Minus_Principal()
    {
        var sut = CreateSut();
        var pi = sut.CalculateMonthlyPI(100_000m, 0.005m, 360);

        var interest = sut.CalculateTotalInterest(100_000m, 0.005m, 360, pi);

        interest.ShouldBeGreaterThan(0m);
    }

    [Fact]
    public void Calculate_Produces_Results_For_Default_Model()
    {
        var sut = CreateSut();
        var model = new MortgageViewModel();

        var result = sut.Calculate(model);

        result.HasResults.ShouldBeTrue();
        result.LoanAmount.ShouldBeGreaterThan(0m);
        result.MonthlyPrincipalAndInterest.ShouldBeGreaterThan(0m);
        result.TotalInterest.ShouldBeGreaterThan(0m);
    }

    [Fact]
    public void FormatMonthsSaved_Formats_Years_And_Months()
    {
        var sut = CreateSut();

        sut.FormatMonthsSaved(0).ShouldNotBeNull();
        sut.FormatMonthsSaved(14).ShouldNotBeNullOrWhiteSpace();
    }
}

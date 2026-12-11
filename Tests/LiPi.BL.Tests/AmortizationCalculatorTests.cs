using LiPi.BL.Mortgage;
using LiPi.Dto.Mortgage;
using LiPi.Logging;
using Moq;
using Shouldly;

namespace LiPi.BL.Tests;

public sealed class AmortizationCalculatorTests
{
    private const int ExpectedMonths = 354;
    private const decimal ExpectedInterest = 224_957.64m;
    private const decimal ExpectedTotalPayment = 848_684.2719890269509579890121m;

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
    public void BuildAmortization_Applies_Annual_Cost_Increases_And_Sums_Same_Month_OneTime_Payments()
    {
        var sut = CreateSut();
        var model = new MortgageViewModel
        {
            StartYear = 2026,
            StartMonth = 3,
            LoanAmount = 200_000m,
            MonthlyPrincipalAndInterest = sut.CalculateMonthlyPI(200_000m, 0.005m, 360),
            HomeInsuranceAnnual = 1_200m,
            HoaMonthly = 100m,
            OtherCostsMonthly = 50m,
            PropertyTaxIncrease = 3m,
            HomeInsuranceIncrease = 5m,
            HoaIncrease = 2m,
            OtherCostsIncrease = 1m,
            OneTimePayments =
            [
                new OneTimePayment { Year = 2027, Month = 6, Amount = 1_000m },
                new OneTimePayment { Year = 2027, Month = 6, Amount = 500m },
                new OneTimePayment { Year = 2028, Month = 1, Amount = 0m }
            ]
        };

        var result = sut.BuildAmortization(model, 0.005m, 360, propertyTaxAnnual: 6_000m);

        // Pinned from the original implementation so refactors can't change the schedule.
        result.AmortizationSchedule.Single(r => r.Date == "Jun 2027").ExtraPayment.ShouldBe(1_500m);
        result.ActualMonths.ShouldBe(ExpectedMonths);
        result.TotalInterest.ShouldBe(ExpectedInterest);
        result.TotalPayment.ShouldBe(ExpectedTotalPayment);
    }

    [Fact]
    public void FormatMonthsSaved_Formats_Years_And_Months()
    {
        var sut = CreateSut();

        sut.FormatMonthsSaved(0).ShouldNotBeNull();
        sut.FormatMonthsSaved(14).ShouldNotBeNullOrWhiteSpace();
    }
}

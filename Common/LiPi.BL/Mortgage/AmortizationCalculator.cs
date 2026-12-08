using System.Globalization;
using LiPi.Dto.Mortgage;
using LiPi.Logging;

namespace LiPi.BL.Mortgage;

public sealed class AmortizationCalculator : IAmortizationCalculator
{
    private readonly ILoggingService _loggingService;

    public AmortizationCalculator(ILoggingService loggingService)
    {
        ArgumentNullException.ThrowIfNull(loggingService);
        _loggingService = loggingService;
    }

    public MortgageViewModel Calculate(MortgageViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var logRequest = new ActivityLogRequest
        {
            Request = SerializeInput(model)
        };

        try
        {
            decimal downPayment = model.DownPaymentIsPercent
                ? model.HomePrice * model.DownPaymentValue / 100m
                : model.DownPaymentValue;
            model.LoanAmount = model.HomePrice - downPayment;

            if (model.LoanAmount <= 0 || model.LoanTermYears <= 0)
            {
                logRequest.Response = "Invalid loan amount or term. Skipping calculation.";
                logRequest.IsSuccess = false;
                logRequest.Level = LoggingLevel.Warning;
                _ = _loggingService.LogMethodAsync<AmortizationCalculator>(
                    nameof(Calculate),
                    logRequest,
                    exception: null);
                model.HasResults = false;
                return model;
            }

            int maxMonths = model.LoanTermYears * 12;
            decimal monthlyRate = model.InterestRate / 100m / 12m;

            model.MonthlyPrincipalAndInterest = CalculateMonthlyPI(model.LoanAmount, monthlyRate, maxMonths);

            decimal propertyTaxAnnual = model.HomePrice * model.PropertyTaxPercent / 100m;
            model.MonthlyPropertyTax = Math.Round(propertyTaxAnnual / 12m, 2);
            model.MonthlyHomeInsurance = Math.Round(model.HomeInsuranceAnnual / 12m, 2);
            model.MonthlyPmi = Math.Round(model.PmiAnnual / 12m, 2);

            model.TotalMonthlyPayment = model.MonthlyPrincipalAndInterest
                                        + model.MonthlyPropertyTax
                                        + model.MonthlyHomeInsurance
                                        + model.MonthlyPmi
                                        + model.HoaMonthly
                                        + model.OtherCostsMonthly;

            model.OriginalMonths = maxMonths;
            model.OriginalTotalInterest = CalculateTotalInterest(model.LoanAmount, monthlyRate, maxMonths, model.MonthlyPrincipalAndInterest);

            BuildAmortization(model, monthlyRate, maxMonths, propertyTaxAnnual);

            model.InterestSaved = model.OriginalTotalInterest - model.TotalInterest;
            model.MonthsSaved = model.OriginalMonths - model.ActualMonths;
            model.MonthsSavedDisplay = FormatMonthsSaved(model.MonthsSaved);

            CalculateKeyMetrics(model);

            model.HasResults = true;

            logRequest.Response = System.Text.Json.JsonSerializer.Serialize(new
            {
                model.LoanAmount,
                model.MonthlyPrincipalAndInterest,
                model.TotalMonthlyPayment,
                model.TotalInterest,
                model.ActualMonths,
                model.PayoffDate,
                model.InterestSaved,
                model.MonthsSaved
            });
            _ = _loggingService.LogMethodSuccessAsync<AmortizationCalculator>(nameof(Calculate), logRequest);
        }
        catch (Exception ex)
        {
            logRequest.IsSuccess = false;
            _ = _loggingService.LogMethodFailureAsync<AmortizationCalculator>(nameof(Calculate), logRequest, ex);

            model.HasResults = false;
        }

        return model;
    }

    public decimal CalculateMonthlyPI(decimal loanAmount, decimal monthlyRate, int totalMonths)
    {
        if (monthlyRate > 0)
        {
            double rate = (double)monthlyRate;
            var factor = rate * Math.Pow(1 + rate, totalMonths)
                         / (Math.Pow(1 + rate, totalMonths) - 1);
            return Math.Round(loanAmount * (decimal)factor, 2);
        }

        return Math.Round(loanAmount / totalMonths, 2);
    }

    public decimal CalculateTotalInterest(decimal loanAmount, decimal monthlyRate, int totalMonths, decimal monthlyPI)
    {
        decimal balance = loanAmount;
        decimal totalInterest = 0;

        for (int i = 0; i < totalMonths && balance > 0; i++)
        {
            decimal interest = Math.Round(balance * monthlyRate, 2);
            decimal principal = monthlyPI - interest;
            if (principal > balance)
            {
                principal = balance;
            }

            balance -= principal;
            totalInterest += interest;
        }

        return totalInterest;
    }

    public MortgageViewModel BuildAmortization(MortgageViewModel model, decimal monthlyRate, int maxMonths, decimal propertyTaxAnnual)
    {
        ArgumentNullException.ThrowIfNull(model);

        var oneTimeLookup = BuildOneTimeLookup(model.OneTimePayments);
        var extraMonthlyStart = new DateTime(model.ExtraMonthlyFromYear, model.ExtraMonthlyFromMonth, 1);
        var extraYearlyStart = new DateTime(model.ExtraYearlyFromYear, model.ExtraYearlyFromMonth, 1);
        var startDate = new DateTime(model.StartYear, model.StartMonth, 1);
        decimal homeValue = model.CurrentHomeValue > 0 ? model.CurrentHomeValue : model.HomePrice;

        decimal balance = model.LoanAmount;
        decimal cumulativeInterest = 0m;
        decimal cumulativePrincipal = 0m;
        decimal totalPaid = 0m;
        decimal annualPrincipal = 0, annualInterest = 0, annualExtra = 0;

        decimal curPropTaxAnnual = propertyTaxAnnual;
        decimal curHomeInsAnnual = model.HomeInsuranceAnnual;
        decimal curHoaMonthly = model.HoaMonthly;
        decimal curOtherMonthly = model.OtherCostsMonthly;

        for (int i = 1; i <= maxMonths && balance > 0; i++)
        {
            var date = startDate.AddMonths(i - 1);

            ApplyAnnualCostIncreases(ref curPropTaxAnnual, ref curHomeInsAnnual, ref curHoaMonthly, ref curOtherMonthly, model, i, date, startDate);

            decimal interestPayment = Math.Round(balance * monthlyRate, 2);
            decimal principalPayment = model.MonthlyPrincipalAndInterest - interestPayment;
            decimal extra = CalculateExtraPayment(model, date, extraMonthlyStart, extraYearlyStart, oneTimeLookup);

            CapPayments(ref principalPayment, ref extra, balance);

            balance -= (principalPayment + extra);
            if (balance < 0)
            {
                balance = 0;
            }

            cumulativeInterest += interestPayment;
            cumulativePrincipal += principalPayment + extra;

            decimal monthlyCosts = Math.Round(curPropTaxAnnual / 12m, 2)
                                   + Math.Round(curHomeInsAnnual / 12m, 2)
                                   + model.MonthlyPmi + curHoaMonthly + curOtherMonthly;
            totalPaid += principalPayment + interestPayment + extra + monthlyCosts;

            model.AmortizationSchedule.Add(CreateAmortizationRow(
                i, date, principalPayment, interestPayment, extra,
                cumulativeInterest, cumulativePrincipal, balance,
                model.LoanAmount, homeValue));

            annualPrincipal += principalPayment;
            annualInterest += interestPayment;
            annualExtra += extra;

            bool yearChanged = i < maxMonths && startDate.AddMonths(i).Year != date.Year;
            bool isLast = balance == 0 || i == maxMonths;

            if (yearChanged || isLast)
            {
                model.AnnualSummary.Add(new AnnualSummaryRow
                {
                    Year = date.Year,
                    Principal = annualPrincipal,
                    Interest = annualInterest,
                    ExtraPayment = annualExtra,
                    TotalInterest = cumulativeInterest,
                    Balance = balance
                });
                annualPrincipal = 0;
                annualInterest = 0;
                annualExtra = 0;
            }

            if (balance == 0)
            {
                model.PayoffDate = date.ToString("MMM yyyy", CultureInfo.InvariantCulture);
                model.ActualMonths = i;
                break;
            }
        }

        if (string.IsNullOrEmpty(model.PayoffDate))
        {
            model.PayoffDate = startDate.AddMonths(maxMonths - 1).ToString("MMM yyyy", CultureInfo.InvariantCulture);
            model.ActualMonths = maxMonths;
        }

        model.TotalInterest = cumulativeInterest;
        model.TotalPayment = totalPaid;

        return model;
    }

    public string FormatMonthsSaved(int months)
    {
        if (months <= 0)
        {
            return "0";
        }

        int years = months / 12;
        int remaining = months % 12;
        if (years > 0 && remaining > 0)
        {
            return $"{years} year{(years > 1 ? "s" : "")} {remaining} month{(remaining > 1 ? "s" : "")}";
        }

        if (years > 0)
        {
            return $"{years} year{(years > 1 ? "s" : "")}";
        }

        return $"{remaining} month{(remaining > 1 ? "s" : "")}";
    }

    public MortgageViewModel CalculateKeyMetrics(MortgageViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        decimal homeValue = model.CurrentHomeValue > 0 ? model.CurrentHomeValue : model.HomePrice;

        model.CurrentEquity = homeValue - model.LoanAmount;
        model.CurrentLtvPercent = homeValue > 0 ? Math.Round(model.LoanAmount / homeValue * 100m, 2) : 0;
        model.TotalUpfrontCost = model.ClosingCosts + model.LoanCosts;

        CalculatePmiCancelDate(model, homeValue);
        CalculateBreakEven(model);
        CalculatePayoffTarget(model);

        return model;
    }

    #region Private Helpers

    private static string SerializeInput(MortgageViewModel model) =>
        System.Text.Json.JsonSerializer.Serialize(new
        {
            model.HomePrice,
            model.DownPaymentValue,
            model.DownPaymentIsPercent,
            model.LoanTermYears,
            model.InterestRate,
            model.ExtraMonthlyPay,
            model.ExtraYearlyPay
        });

    private static Dictionary<(int year, int month), decimal> BuildOneTimeLookup(List<OneTimePayment> payments)
    {
        var lookup = new Dictionary<(int year, int month), decimal>();
        foreach (var otp in payments)
        {
            if (otp.Amount > 0)
            {
                var key = (otp.Year, otp.Month);
                if (lookup.ContainsKey(key))
                {
                    lookup[key] += otp.Amount;
                }
                else
                {
                    lookup[key] = otp.Amount;
                }
            }
        }
        return lookup;
    }

    private static decimal CalculateExtraPayment(
        MortgageViewModel model, DateTime date,
        DateTime extraMonthlyStart, DateTime extraYearlyStart,
        Dictionary<(int year, int month), decimal> oneTimeLookup)
    {
        decimal extra = 0;
        if (model.ExtraMonthlyPay > 0 && date >= extraMonthlyStart)
        {
            extra += model.ExtraMonthlyPay;
        }

        if (model.ExtraYearlyPay > 0 && date >= extraYearlyStart && date.Month == extraYearlyStart.Month)
        {
            extra += model.ExtraYearlyPay;
        }

        if (oneTimeLookup.TryGetValue((date.Year, date.Month), out var otpAmt))
        {
            extra += otpAmt;
        }

        return extra;
    }

    private static void CapPayments(ref decimal principalPayment, ref decimal extra, decimal balance)
    {
        if (principalPayment + extra > balance)
        {
            extra = Math.Max(0, balance - principalPayment);
            principalPayment = balance - extra;
        }
    }

    private static void ApplyAnnualCostIncreases(
        ref decimal propTax, ref decimal homeIns, ref decimal hoa, ref decimal other,
        MortgageViewModel model, int monthIndex, DateTime date, DateTime startDate)
    {
        if (monthIndex > 1 && date.Month == startDate.Month)
        {
            propTax *= 1 + model.PropertyTaxIncrease / 100m;
            homeIns *= 1 + model.HomeInsuranceIncrease / 100m;
            hoa *= 1 + model.HoaIncrease / 100m;
            other *= 1 + model.OtherCostsIncrease / 100m;
        }
    }

    private static AmortizationRow CreateAmortizationRow(
        int monthNumber, DateTime date,
        decimal principal, decimal interest, decimal extra,
        decimal cumulativeInterest, decimal cumulativePrincipal,
        decimal balance, decimal loanAmount, decimal homeValue)
    {
        decimal ltvPct = homeValue > 0 ? Math.Round(balance / homeValue * 100m, 2) : 0;

        return new AmortizationRow
        {
            MonthNumber = monthNumber,
            Date = date.ToString("MMM yyyy", CultureInfo.InvariantCulture),
            Payment = principal + interest,
            Principal = principal,
            Interest = interest,
            ExtraPayment = extra,
            TotalInterest = cumulativeInterest,
            Balance = balance,
            CumulativePrincipal = cumulativePrincipal,
            DebtOutstandingPercent = loanAmount > 0 ? Math.Round(balance / loanAmount * 100m, 1) : 0,
            LtvPercent = ltvPct,
            PrincipalMinusInterest = principal - interest,
            PrincipalInterestRatio = interest > 0 ? Math.Round(principal / (principal + interest) * 100m, 1) : 100
        };
    }

    private static void CalculatePmiCancelDate(MortgageViewModel model, decimal homeValue)
    {
        decimal pmiThreshold = model.PmiCancelLtvPercent / 100m;
        foreach (var row in model.AmortizationSchedule)
        {
            if (homeValue > 0 && row.Balance / homeValue <= pmiThreshold)
            {
                model.PmiCancelMonth = row.MonthNumber;
                model.PmiCancelDate = row.Date;
                break;
            }
        }
    }

    private static void CalculateBreakEven(MortgageViewModel model)
    {
        // Break-even: first month where principal payment >= interest payment
        var startDate = new DateTime(model.StartYear, model.StartMonth, 1);
        var currentDate = DateTime.Now;
        int elapsedMonths = ((currentDate.Year - startDate.Year) * 12) + currentDate.Month - startDate.Month;
        if (elapsedMonths < 0)
        {
            elapsedMonths = 0;
        }

        foreach (var row in model.AmortizationSchedule)
        {
            if (row.Principal >= row.Interest)
            {
                model.BreakEvenMonth = row.MonthNumber;
                model.BreakEvenDate = row.Date;
                model.MonthsToBreakEven = Math.Max(0, row.MonthNumber - elapsedMonths);

                // Calculate extra monthly needed to reach break-even sooner
                // At break-even: principal >= interest, i.e., P&I - interest >= interest
                // meaning balance * monthlyRate <= P&I / 2
                // Amount to pay down to reach that balance from current balance
                if (model.MonthsToBreakEven > 0 && elapsedMonths < model.AmortizationSchedule.Count)
                {
                    decimal currentBalance = elapsedMonths > 0 && elapsedMonths <= model.AmortizationSchedule.Count
                        ? model.AmortizationSchedule[Math.Min(elapsedMonths - 1, model.AmortizationSchedule.Count - 1)].Balance
                        : model.LoanAmount;

                    decimal monthlyRate = model.InterestRate / 100m / 12m;
                    // Break-even balance: where monthlyRate * balance = P&I / 2
                    decimal breakEvenBalance = monthlyRate > 0
                        ? Math.Round(model.MonthlyPrincipalAndInterest / (2m * monthlyRate), 2)
                        : 0;

                    decimal gapToBreakEven = currentBalance - breakEvenBalance;
                    model.AmountToBreakEven = gapToBreakEven > 0
                        ? Math.Round(gapToBreakEven, 2)
                        : 0;
                }

                break;
            }
        }
    }

    private static void CalculatePayoffTarget(MortgageViewModel model)
    {
        model.TargetPrincipal = model.LoanAmount * model.TargetPayoffPercent / 100m;
        int targetMonths = Math.Min(model.TargetPayoffMonths, model.AmortizationSchedule.Count);
        if (targetMonths > 0)
        {
            model.PrincipalPaidInTarget = model.AmortizationSchedule[targetMonths - 1].CumulativePrincipal;
            model.GapToTarget = model.TargetPrincipal - model.PrincipalPaidInTarget;
            if (model.GapToTarget < 0)
            {
                model.GapToTarget = 0;
            }

            model.AdditionalMonthlyToHitTarget = model.GapToTarget > 0 && targetMonths > 0
                ? Math.Round(model.GapToTarget / targetMonths, 2)
                : 0;
        }
    }

    #endregion Private Helpers
}

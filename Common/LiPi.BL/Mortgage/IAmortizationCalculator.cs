using LiPi.Dto.Mortgage;

namespace LiPi.BL.Mortgage;

public interface IAmortizationCalculator
{
    MortgageViewModel Calculate(MortgageViewModel model);

    decimal CalculateMonthlyPI(decimal loanAmount, decimal monthlyRate, int totalMonths);

    decimal CalculateTotalInterest(decimal loanAmount, decimal monthlyRate, int totalMonths, decimal monthlyPI);

    MortgageViewModel BuildAmortization(MortgageViewModel model, decimal monthlyRate, int maxMonths, decimal propertyTaxAnnual);

    string FormatMonthsSaved(int months);

    MortgageViewModel CalculateKeyMetrics(MortgageViewModel model);
}
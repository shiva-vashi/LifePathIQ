namespace LiPi.Dto.Mortgage;

public class MortgageViewModel
{
    // ── Core Inputs ─────────────────────────────────────────
    public decimal HomePrice { get; set; } = 500_000m;

    public decimal DownPaymentValue { get; set; }
    public bool DownPaymentIsPercent { get; set; } = true;
    public int LoanTermYears { get; set; } = 30;
    public decimal InterestRate { get; set; } = 6.875m;
    public int StartMonth { get; set; } = DateTime.Now.Month;
    public int StartYear { get; set; } = DateTime.Now.Year;

    // ── Home Value & Costs ───────────────────────────────────
    public decimal CurrentHomeValue { get; set; } = 500_000m;

    public decimal ClosingCosts { get; set; }
    public decimal LoanCosts { get; set; }
    public decimal PmiCancelLtvPercent { get; set; } = 80m;
    public decimal TargetPayoffPercent { get; set; } = 10m;
    public int TargetPayoffMonths { get; set; } = 60;

    // ── Annual Tax & Cost ───────────────────────────────────
    public decimal PropertyTaxPercent { get; set; }

    public decimal HomeInsuranceAnnual { get; set; }
    public decimal PmiAnnual { get; set; }
    public decimal HoaMonthly { get; set; }
    public decimal OtherCostsMonthly { get; set; }

    // ── Annual Tax & Cost Increase (%) ──────────────────────
    public decimal PropertyTaxIncrease { get; set; }

    public decimal HomeInsuranceIncrease { get; set; }
    public decimal HoaIncrease { get; set; }
    public decimal OtherCostsIncrease { get; set; }

    // ── Extra Payments ──────────────────────────────────────
    public decimal ExtraMonthlyPay { get; set; }

    public int ExtraMonthlyFromMonth { get; set; } = 1;
    public int ExtraMonthlyFromYear { get; set; } = DateTime.Now.Year;

    public decimal ExtraYearlyPay { get; set; }
    public int ExtraYearlyFromMonth { get; set; } = 1;
    public int ExtraYearlyFromYear { get; set; } = DateTime.Now.Year;

    public List<OneTimePayment> OneTimePayments { get; set; } =
    [
        new(), new(), new(), new(), new(),
        new(), new(), new(), new(), new()
    ];

    // ── Computed ────────────────────────────────────────────
    public bool HasResults { get; set; }

    public decimal LoanAmount { get; set; }
    public decimal MonthlyPrincipalAndInterest { get; set; }
    public decimal MonthlyPropertyTax { get; set; }
    public decimal MonthlyHomeInsurance { get; set; }
    public decimal MonthlyPmi { get; set; }
    public decimal TotalMonthlyPayment { get; set; }
    public decimal TotalPayment { get; set; }
    public decimal TotalInterest { get; set; }
    public string PayoffDate { get; set; } = string.Empty;
    public int ActualMonths { get; set; }

    // ── Savings (extra payments vs no extra) ────────────────
    public decimal OriginalTotalInterest { get; set; }

    public decimal InterestSaved { get; set; }
    public int OriginalMonths { get; set; }
    public int MonthsSaved { get; set; }
    public string MonthsSavedDisplay { get; set; } = string.Empty;

    // ── Key Metrics ──────────────────────────────────────────
    public decimal CurrentEquity { get; set; }

    public decimal CurrentLtvPercent { get; set; }
    public string PmiCancelDate { get; set; } = string.Empty;
    public int PmiCancelMonth { get; set; }
    public decimal TotalUpfrontCost { get; set; }
    public string BreakEvenDate { get; set; } = string.Empty;
    public int BreakEvenMonth { get; set; }
    public int MonthsToBreakEven { get; set; }
    public decimal AmountToBreakEven { get; set; }
    public decimal TargetPrincipal { get; set; }
    public decimal PrincipalPaidInTarget { get; set; }
    public decimal GapToTarget { get; set; }
    public decimal AdditionalMonthlyToHitTarget { get; set; }

    public List<AmortizationRow> AmortizationSchedule { get; set; } = [];
    public List<AnnualSummaryRow> AnnualSummary { get; set; } = [];
}

public class OneTimePayment
{
    public decimal Amount { get; set; }
    public int Month { get; set; } = 1;
    public int Year { get; set; } = DateTime.Now.Year;
}

public class AmortizationRow
{
    public int MonthNumber { get; set; }
    public string Date { get; set; } = string.Empty;
    public decimal Payment { get; set; }
    public decimal Principal { get; set; }
    public decimal Interest { get; set; }
    public decimal ExtraPayment { get; set; }
    public decimal TotalInterest { get; set; }
    public decimal Balance { get; set; }

    // ── Extended Metrics ──
    public decimal CumulativePrincipal { get; set; }

    public decimal DebtOutstandingPercent { get; set; }
    public decimal LtvPercent { get; set; }
    public decimal PrincipalMinusInterest { get; set; }
    public decimal PrincipalInterestRatio { get; set; }
}

public class AnnualSummaryRow
{
    public int Year { get; set; }
    public decimal Principal { get; set; }
    public decimal Interest { get; set; }
    public decimal ExtraPayment { get; set; }
    public decimal TotalInterest { get; set; }
    public decimal Balance { get; set; }
}
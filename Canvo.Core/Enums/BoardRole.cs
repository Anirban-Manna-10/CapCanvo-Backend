using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace CapCanvo.Core.Enums;

public enum BoardRole
{
    Owner = 1,
    Editor = 2,
    Viewer = 3,
}


public enum AffectingFactors
{
    [Display(Name = "Expenses not deductible for tax purposes", Description = "core:TaxIncreaseDecreaseFromEffectExpensesNotDeductibleInDeterminingTaxableProfitOrLoss")]
    ExpensesNotDeductible = 1,

    [Display(Name = "Non-taxable income", Description = "core:TaxDecreaseIncreaseFromEffectRevenueExemptFromTaxation")]
    NonTaxableIncome = 2,

    [Display(Name = "Capital allowances in excess of depreciation", Description = "core:TaxIncreaseDecreaseFromEffectCapitalAllowancesDepreciation")]
    ExcessCapitalAllowances = 3,

    [Display(Name = "Utilisation of tax losses", Description = "core:TaxDecreaseFromUtilisationTaxLosses")]
    UtilisationOfTaxLosses = 4,

    [Display(Name = "Unrelieved tax losses carried forward", Description = "core:TaxIncreaseDecreaseFromEffectUnrelievedTaxLossesCarriedForward")]
    UnrelievedTaxLosses = 5,

    [Display(Name = "Adjustments to tax charge in respect of prior periods", Description = "core:IncreaseDecreaseInCurrentTaxFromAdjustmentForPriorPeriods")]
    PriorPeriodAdjustments = 6,

    [Display(Name = "Double taxation relief", Description = "core:DoubleTaxationRelief")]
    DoubleTaxationRelief = 7,

    [Display(Name = "Group relief", Description = "core:TaxIncreaseDecreaseArisingFromGroupReliefTaxReconciliation")]
    GroupRelief = 8,

    [Display(Name = "Research and development tax credit", Description = "core:TaxIncreaseDecreaseFromEffectAdjustmentInResearchDevelopmentTaxCredit")]
    RdTaxCredit = 9,

    [Display(Name = "Marginal relief")]
    MarginalRelief = 10,

    [Display(Name = "Dividends from UK companies",Description = "core:TaxIncreaseDecreaseFromEffectDividendsFromCompanies")]
    UkDividends = 11,

    [Display(Name = "Tax relief on share options", Description = "core:TaxIncreaseDecreaseFromEffectExerciseEmployeeShareOptions")]
    ShareOptionsRelief = 12,

    [Display(Name = "Effect of overseas tax rates", Description = "core:TaxIncreaseDecreaseFromEffectForeignTaxRates")]
    OverseasTaxRateEffect = 13,

    [Display(Name = "Effect of overseas tax rates", Description = "core:TaxIncreaseDecreaseFromEffectForeignTaxRates")]
    OtherEffects = 14
}
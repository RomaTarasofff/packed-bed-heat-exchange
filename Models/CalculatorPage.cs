namespace HeatExchange.Models;

public sealed record CalculatorPage(
    CalculationInput Input,
    CalculationResult? Result,
    IReadOnlyList<SavedCalculation> Variants,
    string? VariantName,
    bool JustSaved);

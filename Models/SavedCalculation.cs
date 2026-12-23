namespace HeatExchange.Models;

public sealed record SavedCalculation(Guid Id, string Name, DateTimeOffset SavedAt, CalculationInput Input);

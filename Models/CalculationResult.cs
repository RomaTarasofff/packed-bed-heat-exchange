namespace HeatExchange.Models;

public sealed record ProfilePoint(
    double Depth, double MaterialTemperature, double GasTemperature, double Difference);

public sealed record CalculationResult(
    double Area,
    double MaterialHeatCapacityRate,
    double GasHeatCapacityRate,
    double MaterialPower,
    double GasPower,
    IReadOnlyList<ProfilePoint> Points);

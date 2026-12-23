using HeatExchange.Models;

namespace HeatExchange.Services;

public sealed class HeatTransferCalculator
{
    public CalculationResult Calculate(CalculationInput input)
    {
        var area = Math.PI * input.ShaftDiameter * input.ShaftDiameter / 4;
        var materialRate = 1000 * input.MaterialFlow * input.MaterialCapacity;
        var gasRate = 1000 * input.GasVelocity * area * input.GasCapacity;
        var conductance = input.HeatTransfer * area * input.Height;
        var material = conductance / materialRate;
        var gas = conductance / gasRate;
        var exponent = gas - material;

        // For k > 0, scale the equations by exp(-kH) so no exponential can overflow.
        var scaleExponent = Math.Max(0, exponent);
        var denominator = Math.Exp(-scaleExponent) + gas * IntegralFactor(-Math.Abs(exponent));
        var inletDifference = input.MaterialInlet - input.GasInlet;

        var points = new ProfilePoint[input.Intervals + 1];
        for (var index = 0; index < points.Length; index++)
        {
            var fraction = (double)index / input.Intervals;
            var remaining = 1 - fraction;
            var materialScale = Math.Exp(-scaleExponent * remaining);
            var gasScale = Math.Exp(Math.Min(0, exponent) * fraction);
            var materialChange = material / denominator * (fraction * IntegralFactor(-Math.Abs(exponent) * fraction)) * materialScale;
            var gasChange = gas / denominator * (remaining * IntegralFactor(-Math.Abs(exponent) * remaining)) * gasScale;

            points[index] = new ProfilePoint(
                input.Height * fraction,
                input.MaterialInlet - inletDifference * materialChange,
                input.GasInlet + inletDifference * gasChange,
                inletDifference / denominator * (materialScale * gasScale));
        }

        return new CalculationResult(
            area, materialRate, gasRate,
            materialRate * (input.MaterialInlet - points[^1].MaterialTemperature) / 1000,
            gasRate * (points[0].GasTemperature - input.GasInlet) / 1000,
            points);
    }

    // Integral of exp(x*t) for 0 <= t <= 1, including its limit at x = 0.
    private static double IntegralFactor(double x) =>
        Math.Abs(x) < 1e-5 ? 1 + x * (0.5 + x / 6) : (Math.Exp(x) - 1) / x;
}

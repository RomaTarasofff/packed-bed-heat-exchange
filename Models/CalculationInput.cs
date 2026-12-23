using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HeatExchange.Models;

public sealed record CalculationInput
{
    private const double MinPositive = 0.000001;
    private const double MaxValue = 1000000;
    private const string PositiveRange = "Введите число от 0,000001 до 1 000 000.";
    private const string TemperatureRange = "Введите температуру от −273,15 до 1 000 000 °C.";

    [BindRequired]
    [Display(Name = "Высота слоя H, м")]
    [Range(MinPositive, MaxValue, ErrorMessage = PositiveRange)]
    public double Height { get; set; } = 3;

    [BindRequired]
    [Display(Name = "Диаметр шахты D, м")]
    [Range(MinPositive, MaxValue, ErrorMessage = PositiveRange)]
    public double ShaftDiameter { get; set; } = 2;

    [BindRequired]
    [Display(Name = "Материал на входе, °C")]
    [Range(-273.15, MaxValue, ErrorMessage = TemperatureRange)]
    public double MaterialInlet { get; set; } = 600;

    [BindRequired]
    [Display(Name = "Газ на входе, °C")]
    [Range(-273.15, MaxValue, ErrorMessage = TemperatureRange)]
    public double GasInlet { get; set; }

    [BindRequired]
    [Display(Name = "Расход материала, кг/с")]
    [Range(MinPositive, MaxValue, ErrorMessage = PositiveRange)]
    public double MaterialFlow { get; set; } = 1.72;

    [BindRequired]
    [Display(Name = "Теплоёмкость материала, кДж/(кг·К)")]
    [Range(MinPositive, MaxValue, ErrorMessage = PositiveRange)]
    public double MaterialCapacity { get; set; } = 1.49;

    [BindRequired]
    [Display(Name = "Скорость газа, м/с")]
    [Range(MinPositive, MaxValue, ErrorMessage = PositiveRange)]
    public double GasVelocity { get; set; } = 0.78;

    [BindRequired]
    [Display(Name = "Теплоёмкость газа, кДж/(м³·К)")]
    [Range(MinPositive, MaxValue, ErrorMessage = PositiveRange)]
    public double GasCapacity { get; set; } = 1.31;

    [BindRequired]
    [Display(Name = "Объёмная теплоотдача, Вт/(м³·К)")]
    [Range(0, MaxValue, ErrorMessage = "Введите число от 0 до 1 000 000.")]
    public double HeatTransfer { get; set; } = 2460;

    [BindRequired]
    [Display(Name = "Число интервалов")]
    [Range(1, 500, ErrorMessage = "Введите целое число от 1 до 500.")]
    public int Intervals { get; set; } = 6;
}

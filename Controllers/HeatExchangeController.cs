using HeatExchange.Models;
using HeatExchange.Services;
using Microsoft.AspNetCore.Mvc;

namespace HeatExchange.Controllers;

public sealed class HeatExchangeController(HeatTransferCalculator calculator) : Controller
{
    [HttpGet]
    public IActionResult Index() => ShowCalculation(new CalculationInput());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index([Bind(Prefix = "Input")] CalculationInput input) => ShowCalculation(input);

    private IActionResult ShowCalculation(CalculationInput input) =>
        View(nameof(Index), new CalculatorPage(input, ModelState.IsValid ? calculator.Calculate(input) : null));
}

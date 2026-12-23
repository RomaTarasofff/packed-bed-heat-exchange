using HeatExchange.Models;
using HeatExchange.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HeatExchange.Controllers;

public sealed class HeatExchangeController(
    HeatTransferCalculator calculator,
    CalculationStore store,
    ILogger<HeatExchangeController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(Guid? variant, bool saved, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        if (variant is null)
        {
            return await ShowCalculationAsync(new CalculationInput(), null, token);
        }

        var item = await store.FindAsync(variant.Value, token);
        return item is null
            ? NotFound("Вариант расчёта не найден.")
            : await ShowCalculationAsync(item.Input, item.Name, token, saved);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Index(
        [Bind(Prefix = "Input")] CalculationInput input, string? variantName, CancellationToken token) =>
        ShowCalculationAsync(input, variantName, token);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(
        [Bind(Prefix = "Input")] CalculationInput input, string? variantName, CancellationToken token)
    {
        var name = variantName?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 80)
        {
            ModelState.AddModelError(nameof(variantName), "Введите название длиной от 1 до 80 символов.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                var item = await store.SaveAsync(name!, input, token);
                return RedirectToAction(nameof(Index), new { variant = item.Id, saved = true });
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                logger.LogError(exception, "Could not save calculation");
                ModelState.AddModelError(nameof(variantName), "Не удалось записать вариант на диск.");
            }
        }

        return await ShowCalculationAsync(input, variantName, token);
    }

    private async Task<IActionResult> ShowCalculationAsync(
        CalculationInput input, string? variantName, CancellationToken token, bool justSaved = false)
    {
        // A missing variant name does not prevent displaying a valid calculation.
        var validInput = ModelState.Where(entry => entry.Key != nameof(variantName))
            .All(entry => entry.Value?.ValidationState != ModelValidationState.Invalid);
        var variants = await store.ListAsync(token);
        return View(nameof(Index), new CalculatorPage(
            input, validInput ? calculator.Calculate(input) : null, variants, variantName, justSaved));
    }
}

using System.Globalization;
using HeatExchange.Binding;
using Microsoft.AspNetCore.DataProtection;
using HeatExchange.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new DecimalModelBinderProvider());
    options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(
        _ => "Заполните это поле.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (_, _) => "Проверьте формат числа.");
});
builder.Services.AddSingleton<HeatTransferCalculator>();
builder.Services.AddSingleton<CalculationStore>();
builder.Services.AddDataProtection().PersistKeysToFileSystem(
    new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys")));

var app = builder.Build();
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new("ru-RU"),
    SupportedCultures = [CultureInfo.GetCultureInfo("ru-RU")],
    SupportedUICultures = [CultureInfo.GetCultureInfo("ru-RU")],
    RequestCultureProviders = []
});

app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=HeatExchange}/{action=Index}");
app.Run();

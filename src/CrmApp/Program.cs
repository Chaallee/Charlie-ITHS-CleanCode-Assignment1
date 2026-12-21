using CrmApp;
using CrmApp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<ICustomerRepository>(new InMemoryCustomerRepository(Store.Customers));
builder.Services.AddSingleton<INoteRepository>(new InMemoryNoteRepository(Store.Notes));
builder.Services.AddScoped<ICrmService, CrmService>();
builder.Services.AddScoped<CustomerRegistration>();

builder.Services.AddSingleton<IPricingRule, StandardPricing>();
builder.Services.AddSingleton<IPricingRule, PremiumPricing>();
builder.Services.AddSingleton<IPricingRule, VipPricing>();
builder.Services.AddSingleton<IPricingRule, PartnerPricing>();
builder.Services.AddSingleton<PriceCalculator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();


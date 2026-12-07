using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectIdeasMini.Data;
using ProjectIdeasMini.Data.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ProjectIdeasDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddScoped<IProjectIdeaService, ProjectIdeaService>();

// AutoMapper открива профилите (наследници на Profile) от Web проекта.
builder.Services.AddAutoMapper(cfg => { }, typeof(Program));

builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(options =>
    options.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));

builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

    // Глобална CSRF защита: изисква валиден antiforgery token за POST и другите
    // методи извън GET, HEAD, OPTIONS и TRACE.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Съобщения на български при стойности, които не могат да се преобразуват (напр. "abc" за число).
    var messages = options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Стойността „{value}“ не е валидна за полето „{field}“.");
    messages.SetValueMustBeANumberAccessor(field => $"Полето „{field}“ трябва да е число.");
    messages.SetValueMustNotBeNullAccessor(value => $"Стойността „{value}“ не е валидна.");
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProjectIdeasDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

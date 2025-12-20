using COGNITA.Filters;
using COGNITA.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8080);
});


// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Permite resolver filtros registrados via DI quando usado [ServiceFilter(typeof(...))]
    options.Filters.AddService<AuthFilter>();
});
builder.Services.AddRazorPages();

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(1);
});

// Registrar filtros e serviços usados pelo projeto
builder.Services.AddScoped<AuthFilter>();
builder.Services.AddScoped<AutorOuAdminFilter>();
builder.Services.AddScoped<GlobalExceptionFilter>();

// Serviços da aplicação (ajuste tempos de vida conforme necessidade)
builder.Services.AddSingleton<BackupService>(); // se existir
builder.Services.AddSingleton<JsonDatabase>();  // se JsonDatabase puder ser singleton
builder.Services.AddScoped<QuestaoService>();
builder.Services.AddScoped<UsuarioService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session deve estar disponível antes de autenticação/autorizaçao e filtros que a usam
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
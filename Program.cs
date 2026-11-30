using Microsoft.EntityFrameworkCore;
using TrabalhoProjetoBloco.Data;
using TrabalhoProjetoBloco.Servicos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<SistemaMedico>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Injeção de dependência dos serviços
builder.Services.AddScoped<IServicoPaciente, ServicoPaciente>();
builder.Services.AddScoped<IServicoConsulta, ServicoConsulta>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SistemaMedico>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
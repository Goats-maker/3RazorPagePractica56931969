using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Capitulo4AspRazor6931969.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<Capitulo4AspRazor6931969Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Capitulo4AspRazor6931969Context") ?? throw new InvalidOperationException("Connection string 'Capitulo4AspRazor6931969Context' not found.")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

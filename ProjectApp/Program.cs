using Microsoft.EntityFrameworkCore;
using DotNetEnv;
using ProjectApp.Data;
using ProjectApp.Repositories;
using ProjectApp.Services;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// servisleri ekledim
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// bağlantı bilgisi .env den geliyor
var conn = Environment.GetEnvironmentVariable("CONNECTION_STRING");
builder.Services.AddDbContext<AppDbContext>(x => x.UseSqlServer(conn));

// repository ve service bağlantılarını tanımladım
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<ProductService>();

// frontend (Next.js) bağlantısına izin verdim
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// geliştirme ortamında swagger aktif
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// cors ve https yönlendirmesi
app.UseCors("frontend");
app.UseHttpsRedirection();

// controllerlar
app.MapControllers();

app.Run();

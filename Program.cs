using ClinicMangementSystem;
using ClinicMangementSystem.Contexts;
using ClinicMangementSystem.Profiles;
using ClinicMangementSystem.Repositories.Classes;
using ClinicMangementSystem.Repositories.Inrerfaces;
using ClinicMangementSystem.Services.Classes;
using ClinicMangementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();




builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
builder.Services.AddScoped<IClinicService, ClinicService>();

builder.Services.AddAutoMapper(config =>
{
    config.AddProfile(new MappingProfile());
});



builder.Services.AddDbContext<ClinicDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSwaggerGen();

var app = builder.Build();



await app.MigrateAndSeedDatabase();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Server.API.Infrastructures;
using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Core.Services;
using Server.Core.UnitOfWorks;
using Server.Repository.Context;
using Server.Repository.Repositories;
using Server.Repository.UnitOfWorks;
using Server.Service.Mapping;
using Server.Service.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
 options.UseSqlite(builder.Configuration.GetConnectionString("SqliteConnection")).EnableSensitiveDataLogging());

//Services
builder.Services.AddProjectServices();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

//Validations
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();



var app = builder.Build();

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

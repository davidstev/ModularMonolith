using Submission.API;
using Submission.API.Endpoints;
using Submission.Application;
using Submission.Persistence;

var builder = WebApplication.CreateBuilder(args);

#region Add services to the container

builder.Services
    .AddApiServices(builder.Configuration)
    .AddApplicationServices(builder.Configuration)
    .AddPersistenceServices(builder.Configuration);

#endregion

var app = builder.Build();

#region use services

app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting();
app.MapAllEndpoints();

#endregion

// Add first DB migration and then seed data in development environment

if (app.Environment.IsDevelopment())
{
    //todo: Seed Database
       app.UseDeveloperExceptionPage();
}

app.Run();

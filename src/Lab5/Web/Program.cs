using Core;
using Infrastructure;
using Microsoft.AspNetCore.Builder;
using Presentation.Http;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddPresentationHttp();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCore();

WebApplication app = builder.Build();
app.MapControllers();
app.Run();
using eCommerce.API.Middlewares;
using eCommerce.Core;
using eCommerce.Core.Mappers;
using eCommerce.Infrastructure;
using System.Text.Json.Serialization;



var builder = WebApplication.CreateBuilder(args);
//Add Infrastructure Services
builder.Services.AddInfrastuctraction();
//Add Core Services
builder.Services.AddCore();
//builder.Services.AddAutoMapper(typeof(UserMappingProfiler));
builder.Services.AddAutoMapper(typeof(MappingProfiler));

//Add Controllers to the service collection
builder.Services.AddControllers().AddJsonOptions(option=> option.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.UseExceptionHandlingMiddleware();
app.UseRouting();
app.UseMiddleware<ValidationMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();

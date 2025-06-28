using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration);

// Setup JWT Bearer Authentication using Azure AD
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
builder.Services.AddAuthentication("AzureAD")
    .AddJwtBearer("AzureAD", options =>
    {
        options.Authority = $"https://login.microsoftonline.com/{builder.Configuration["AzureAd:TenantId"]}";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuers = new[]
            {
                $"https://sts.windows.net/{builder.Configuration["AzureAd:TenantId"]}/",
                $"https://login.microsoftonline.com/{builder.Configuration["AzureAd:TenantId"]}/v2.0"
            },
            ValidAudiences = new[]
            {
                $"api://{builder.Configuration["AzureAd:ClientId"]}",
                builder.Configuration["AzureAd:ClientId"]
            }
        };

    });



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();

app.UseAuthentication(); // Required before UseAuthorization()

app.UseAuthorization();

await app.UseOcelot();

app.MapControllers();

app.Run();

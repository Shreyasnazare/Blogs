using RedisCache.Model;
using RedisCache.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Redis configuration
builder.Services.Configure<RedisSettings>(
    builder.Configuration.GetSection("RedisSettings"));

// Redis service
builder.Services.AddSingleton<IRedisService, RedisService>();  // Add singleton and redis connection can be expensive  if we make new connection for each call

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

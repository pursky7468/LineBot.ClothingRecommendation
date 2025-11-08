using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ===== 1. Add Controllers =====
builder.Services.AddControllers();

// ===== 2. Add Application Layer (MediatR + Validation) =====
builder.Services.AddApplication();

// ===== 3. Add Infrastructure Layer (DbContext + Repositories) =====
builder.Services.AddInfrastructure(builder.Configuration);

// ===== 4. Add LINE Bot SDK Configuration =====
builder.Services.AddSingleton(sp =>
{
    var channelAccessToken = builder.Configuration["LineBot:ChannelAccessToken"]
        ?? throw new InvalidOperationException("LINE ChannelAccessToken is not configured");
    return new isRock.LineBot.Bot(channelAccessToken);
});

// ===== 5. Add OpenAPI/Swagger for development =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ===== Configure HTTP request pipeline =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

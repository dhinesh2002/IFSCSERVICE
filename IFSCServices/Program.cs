using IFSCServices.HttpClients;
using IFSCServices.Interfaces;
using IFSCServices.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IIFSCService,IFSCService>();
builder.Services.AddSwaggerGen();

var ifscApiBAseUrl = builder.Configuration["IFSCAppUrl:BaseUrl"];

builder.Services.AddHttpClient<IFSCClient>(
    client =>
    {
        client.BaseAddress = new Uri(ifscApiBAseUrl!);
    });

var app = builder.Build();
//Development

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

using Clean_arch.Api;
using Clean_arch.Config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

ProjectBootstrapper.Init(builder.Services, builder.Configuration.GetConnectionString("DefaultConnection"));


builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(MapProfile).Assembly);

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

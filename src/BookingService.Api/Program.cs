using System.Reflection;
using System.Text.Json.Serialization;
using BookingService.Api.BackgroundJobs;
using BookingService.Api.ErrorHandling;
using BookingService.Application;
using BookingService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    // Статусы в JSON строками ("Reserved"), а не числами (1)
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddHostedService<ExpiredBookingsCleanupJob>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Booking Service API",
        Version = "v1",
        Description = "Бронирование мест на мероприятия: гости, площадки, мероприятия, брони и билеты."
    });

    // Подключаем XML-комментарии (///) из Api и Application: описания методов и полей DTO
    foreach (var assembly in new[] { Assembly.GetExecutingAssembly(), typeof(BookingService.Application.DependencyInjection).Assembly })
    {
        var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{assembly.GetName().Name}.xml");
        if (File.Exists(xmlPath))
            options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

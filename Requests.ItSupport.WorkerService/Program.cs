using Coravel;
using Coravel.Scheduling.Schedule.Interfaces;
using Requests.ItSupport.WorkerService;
using Requests.Shared;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog(loggerConfiguration
    => loggerConfiguration.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddWindowsService(opt => {
    opt.ServiceName = "Krost.Requests.ItSupport.WorkerService";
});

builder.Services.AddScheduler();

//string[] postfixes = ["Repository", "Service"];
//builder.Services.Scan(scan => scan
//    .FromAssemblies([
//        typeof(ServiceDeskRequestCommandService).Assembly,
//        typeof(ICurrentUserRepository).Assembly,
//    ])
//    .AddClasses(types => types.Where(type => postfixes.Any(type.Name.EndsWith)))
//    .AsMatchingInterface()
//    .WithScopedLifetime());

builder.Services.AddScoped<ICurrentUserRepository, CurrentUserRepository>();
builder.Services.AddScoped(typeof(CancellationToken), _ => CancellationToken.None);


var host = builder.Build();

var schedulerLogger = host.Services.GetRequiredService<ILogger<IScheduler>>();
host.Services
    .UseScheduler(scheduler =>
    {
        scheduler
            .Schedule<NotifyAboutResponsePendingExpiration>()
            .DailyAtHour(4) // 04 UTC, 07 GMT
            .PreventOverlapping(nameof(NotifyAboutResponsePendingExpiration));
    })
    .OnError(exception => schedulerLogger.LogError(exception, "Произошла ошибка при обработке очереди задач"));

host.Run();

using Coravel;
using Coravel.Scheduling.Schedule.Interfaces;
using Krost.EmailSending.Core;
using Krost.Net.Infrastructure.Emails;
using Krost.UI.Notifications;
using Microsoft.EntityFrameworkCore;
using Requests.ServiceDesk.Approving;
using Requests.ServiceDesk.Database;
using Requests.ServiceDesk.Employees;
using Requests.ServiceDesk.Requests;
using Requests.ServiceDesk.Requests.Services;
using Requests.ServiceDesk.Timers;
using Requests.Shared;
using Requests.Shared.Approving;
using Requests.Shared.Employee;
using Requests.Shared.Employee.Settings;
using Requests.Shared.FileStorage;
using Requests.WorkerService;
using Requests.WorkerService.Jobs;
using Requests.WorkerService.Stubs;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog(loggerConfiguration
    => loggerConfiguration.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddWindowsService(opt => {
    opt.ServiceName = "Krost.Requests.WorkerService";
});

builder.Services.AddScheduler();

builder.Services.AddScoped<RejectRequestsInResponsePending>();
builder.Services.AddScoped<NotifyAboutResponsePendingExpiration>();
builder.Services.AddScoped<ResumePausedRequests>();
builder.Services.AddScoped<EscalateRequestTimers>();
builder.Services.AddScoped<CloseServiceDeskRequests>();

string[] postfixes = ["Repository", "Service"];
builder.Services.Scan(scan => scan
    .FromAssemblies([
        typeof(ServiceDeskRequestCommandService).Assembly,
        typeof(ICurrentUserRepository).Assembly,
    ])
    .AddClasses(types => types.Where(type => postfixes.Any(type.Name.EndsWith)))
    .AsMatchingInterface()
    .WithScopedLifetime());

builder.Services.AddScoped<IServiceDeskRequestFactory, ServiceDeskRequestFactory>();
builder.Services.AddScoped<IServiceDeskRequestDefaultApprovingStagesProvider, ServiceDeskApprovingStagesProvider>();
builder.Services.AddScoped<ITimeCalculator, TimeCalculator>();

builder.Services.AddScoped<IEmployeeRepository<ServiceDeskEmployee>, ServiceDeskEmployeeRepository>();
builder.Services.AddScoped(typeof(IAttachmentService<>), typeof(AttachmentService<>));
builder.Services.AddScoped(typeof(IApprovingService<,>), typeof(ApprovingService<,>));

builder.Services.AddScoped<ICurrentUserRepository, CurrentUserRepository>();

builder.Services.AddScoped(typeof(CancellationToken), _ => CancellationToken.None);

builder.Services.AddScoped<IEmployeeSettingsRepository, ServiceDeskEmployeeSettingsRepository>();

builder.Services.AddScoped<IExchangeEmailSendingService, ExchangeEmailSendingService>();

builder.Services.AddDbContext<ServiceDeskDbContext>(options => options
    .UseSqlServer(builder.Configuration.GetConnectionString("helpdesk"))
    .EnableDetailedErrors(builder.Environment.IsDevelopment())
    .EnableSensitiveDataLogging(builder.Environment.IsDevelopment()));

builder.Services.AddNotificationsServices(
    builder.Configuration.GetConnectionString("ui") ?? throw new Exception(),
    builder.Environment.IsDevelopment());
builder.Services.AddKrostEmailSending(
    builder.Configuration.GetConnectionString("krost") ?? throw new Exception(),
    builder.Environment.IsDevelopment());

builder.Services.Decorate<IAlertService, AlertServiceStub>();
builder.Services.Decorate<IEmailQueueService, EmailQueueServiceStub>();

var host = builder.Build();

var schedulerLogger = host.Services.GetRequiredService<ILogger<IScheduler>>();
host.Services
    .UseScheduler(scheduler =>
    {
        scheduler
            .Schedule<NotifyAboutResponsePendingExpiration>()
            .DailyAtHour(4) // 04 UTC, 07 GMT
            .PreventOverlapping(nameof(NotifyAboutResponsePendingExpiration));

        scheduler
            .Schedule<CloseServiceDeskRequests>()
            .DailyAtHour(17) // 17 UTC, 20 GMT
            .PreventOverlapping(nameof(CloseServiceDeskRequests));

        scheduler
            .Schedule<RejectRequestsInResponsePending>()
            .DailyAtHour(18) // 18 UTC, 21 GMT
            .PreventOverlapping(nameof(RejectRequestsInResponsePending));

        scheduler
            .Schedule<ResumePausedRequests>()
            .EveryMinute()
            .PreventOverlapping(nameof(ResumePausedRequests));

        scheduler
            .Schedule<EscalateRequestTimers>()
            .EveryMinute()
            .PreventOverlapping(nameof(EscalateRequestTimers));
    })
    .OnError(exception => schedulerLogger.LogError(exception, "Произошла ошибка при обработке очереди задач"));

host.Run();

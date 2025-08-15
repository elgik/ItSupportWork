using Krost.EmailSending.Core;
using Krost.Net.Infrastructure.Web;
using Krost.Net.Infrastructure.Web.Authentication;
using Krost.Net.Infrastructure.Web.Authorization;
using Krost.UI.Notifications;
using Microsoft.AspNetCore.Authorization;
using Requests.ItSupport.Api;
using Requests.ItSupport.Api.Authentication;
using Requests.ItSupport.Application;
using Requests.ItSupport.Domain.Requests;
using Requests.Shared;
using Requests.Shared.Approving;
using Requests.Shared.FileStorage;
using Requests.Shared.Notifications.Stubs;
using Requests.Shared.UserGridSettings;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(loggerConfiguration
    => loggerConfiguration.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddExceptionHandler<ExceptionToProblemDetailsHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddResponseCompression(opt => opt.EnableForHttps = true);

builder.Services.AddControllers(options =>
{
    options.ModelBinderProviders.Insert(0, new DataSourceLoadOptionsBaseBinderProvider());
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

builder.Services.AddLazyCache();

builder.Services
    .AddAuthentication(AsuCookieAuthenticationOptions.SchemeName)
    .AddScheme<AsuCookieAuthenticationOptions, AsuCookieAuthenticationHandler>(AsuCookieAuthenticationOptions.SchemeName, opt => { })
    .AddJwtBearer(ExternalJwtSchemeOptions.SchemeName, options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidIssuer = ExternalJwtSchemeOptions.Issuer,
            ValidAudience = ExternalJwtSchemeOptions.Audience,
            IssuerSigningKey = ExternalJwtSchemeOptions.Key,
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetDefaultPolicy(new AuthorizationPolicyBuilder(AsuCookieAuthenticationOptions.SchemeName)
        .RequireAuthenticatedUser()
        .Build());

string[] postfixes = ["Repository", "Service"];
builder.Services.Scan(scan => scan
    .FromAssemblies([
        typeof(Request).Assembly,
        typeof(RequestApplicationCommandService).Assembly,
        typeof(ICurrentUserRepository).Assembly,
    ])
    .AddClasses(types => types.Where(type => postfixes.Any(type.Name.EndsWith)))
    .AsMatchingInterface()
    .WithScopedLifetime());

builder.Services.AddScoped<ICurrentUserRepository, CurrentUserRepository>();
builder.Services.AddScoped(typeof(IAttachmentService<>), typeof(AttachmentService<>));
builder.Services.AddScoped(typeof(IApprovingService<,>), typeof(ApprovingService<,>));
builder.Services.AddScoped(typeof(IUserGridSettingsService<>), typeof(UserGridSettingsService<>));

builder.Services.AddScoped<IAuthorizationHandler, LocalNetworkRequirementHandler>();
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, ForbiddenAuthorizationMiddlewareResultHandler>();

var isDevelopment = builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Local");
//builder.Services.AddDbContext<CopyCenterDbContext>(options => options
//    .UseSqlServer(builder.Configuration.GetConnectionString("helpdesk"))
//    .EnableDetailedErrors(isDevelopment)
//    .EnableSensitiveDataLogging(isDevelopment));

builder.Services.AddNotificationsServices(
    builder.Configuration.GetConnectionString("ui") ?? throw new Exception(),
    isDevelopment);
builder.Services.AddKrostEmailSending(
    builder.Configuration.GetConnectionString("krost") ?? throw new Exception(),
    isDevelopment);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped(typeof(CancellationToken), serviceProvider =>
{
    var httpContext = serviceProvider.GetService<IHttpContextAccessor>();
    return httpContext?.HttpContext?.RequestAborted ?? CancellationToken.None;
});

//builder.Services.AddValidatorsFromAssemblyContaining<CreateFrom1CRequestValidator>();

builder.Services.Decorate<IAlertService, AlertServiceStub>();
builder.Services.Decorate<IEmailQueueService, EmailQueueServiceStub>();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//app.MapOpenApi();
//}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseResponseCompression();

app.UseAuthorization();

app.MapControllers();

app.Run();

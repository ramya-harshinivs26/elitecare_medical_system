using AutoMapper;
using FluentValidation;
using MedicalInsurance.API.Middleware;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Mappings;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Infrastructure.SeedData;
using MedicalInsurance.Application.Validators;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;
using MedicalInsurance.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;
using System.IdentityModel.Tokens.Jwt;

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
var builder = WebApplication.CreateBuilder(args);

// ======================================================
// Configure Serilog
// ======================================================
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();


// ======================================================
// Add Localization
// ======================================================

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

builder.Services.AddHttpContextAccessor();

//AutoMapper Configuration
builder.Services.AddAutoMapper(cfg => 
{
    cfg.AddMaps(typeof(MedicalInsurance.Application.Mappings.InsureeProfile).Assembly);
});  

builder.Services.AddScoped<
    IInsureeService,
    InsureeService>();


builder.Services.AddScoped<
    IInsureeRepository,
    InsureeRepository>();

builder.Services.AddScoped<
    IInsureeNumberGenerator,
    InsureeNumberGenerator>();

builder.Services.AddScoped<
    IPolicyRepository,
    PolicyRepository>();

builder.Services.AddScoped<
    IPolicyService,
    PolicyService>();

builder.Services.AddScoped<
    IPolicyManagementService,
    PolicyManagementService>();

builder.Services.AddScoped<
    IPolicyNumberGenerator,
    PolicyNumberGenerator>();

builder.Services.AddScoped<
    IWaitingPeriodCalculator,
    WaitingPeriodCalculator>();

builder.Services.AddScoped<
    IMedicalHistoryRepository,
    MedicalHistoryRepository>();

builder.Services.AddScoped<
    IMedicalHistoryService,
    MedicalHistoryService>();

builder.Services.AddScoped<
    IClaimReviewRepository,
    ClaimReviewRepository>();

builder.Services.AddScoped<
    IClaimReviewService,
    ClaimReviewService>();

builder.Services.AddScoped<
    IClaimQueryRepository,
    ClaimQueryRepository>();

builder.Services.AddScoped<
    IClaimQueryService,
    ClaimQueryService>();

builder.Services.AddScoped<
    IDocumentVerificationRepository,
    DocumentVerificationRepository>();

builder.Services.AddScoped<
    IDocumentVerificationService,
    DocumentVerificationService>();

builder.Services.AddScoped<
    IClaimStatusHistoryRepository,
    ClaimStatusHistoryRepository>();

builder.Services.AddScoped<
    IClaimStatusHistoryService,
    ClaimStatusHistoryService>();

// ======================================================
// Add Controllers
// ======================================================

builder.Services.AddControllers();
builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    });

// ======================================================
// CORS Configuration
// ======================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ======================================================
// Swagger
// ======================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<AcceptLanguageHeaderOperationFilter>();
}); 

// ======================================================
// Database Connection
// ======================================================

builder.Services.AddDbContext<MedicalInsuranceDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ======================================================
// Identity & JWT Configuration
// ======================================================

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<MedicalInsuranceDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.MapInboundClaims = false; // Disable default mapping for .NET 8
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"] ?? "super_secret_key_12345678901234567890")),
        RoleClaimType = "role",
        NameClaimType = "unique_name"
    };
});


// ======================================================
// Dependency Injection
// ======================================================

builder.Services.AddScoped<IInsureeRepository,
    InsureeRepository>();

builder.Services.AddScoped<IPolicyRepository,
    PolicyRepository>();

builder.Services.AddScoped<InsureeService>();

builder.Services.AddScoped<PolicyService>();

builder.Services.AddScoped<
    IClaimDocumentRepository,
    ClaimDocumentRepository>();

builder.Services.AddScoped<
    IClaimService,
    ClaimService>();

builder.Services.AddScoped<
    IClaimNumberGenerator,
    ClaimNumberGenerator>();

builder.Services.AddScoped<
    IClaimRepository,
    ClaimRepository>(); 

builder.Services.AddScoped<
    IClaimService,
    ClaimService>();

builder.Services.AddScoped<
    IClaimDocumentService,
    ClaimDocumentService>();

builder.Services.AddScoped<
    IClaimValidationService,
    ClaimValidationService>();

builder.Services.AddScoped<
    ICoverageValidationService,
    CoverageValidationService>();

builder.Services.AddScoped<
    IWaitingPeriodValidationService,
    WaitingPeriodValidationService>();

builder.Services.AddScoped<
    IClaimNumberGenerator,
    ClaimNumberGenerator>();

builder.Services.AddScoped<
    IMedicalHistoryRepository,
    MedicalHistoryRepository>();

builder.Services.AddScoped<
    IMedicalHistoryService,
    MedicalHistoryService>();

builder.Services.AddScoped<
    IValidator<CreateMedicalHistoryDTO>,
    MedicalHistoryValidator>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IHospitalRepository, HospitalRepository>();
builder.Services.AddScoped<IHospitalService, HospitalService>();
builder.Services.AddScoped<IHospitalUserRepository, HospitalUserRepository>();
builder.Services.AddScoped<IHospitalUserService, HospitalUserService>();

builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ISettlementRepository, SettlementRepository>();
builder.Services.AddScoped<ISettlementService, SettlementService>();

// ======================================================
// FluentValidation
// ======================================================


builder.Services.AddValidatorsFromAssemblyContaining<
    InsureeValidator>();

builder.Services.AddValidatorsFromAssemblyContaining<
    CustomerPolicyValidator>();



var app = builder.Build();

// ======================================================
// Seed Database
// ======================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await IdentitySeeder.SeedAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// ======================================================
// Localization Configuration
// ======================================================

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("ta-IN")
};

var options = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

options.RequestCultureProviders.Insert(0,
    new AcceptLanguageHeaderRequestCultureProvider());

app.UseRequestLocalization(options);




// ======================================================
// Swagger Middleware
// ======================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}


// ======================================================
// Middleware
// ======================================================

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,

    RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new QueryStringRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider()
    }
});

app.UseCors("AllowAll");

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

// ======================================================
// Map Controllers
// ======================================================

app.MapControllers();

app.Run();
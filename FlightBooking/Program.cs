using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using Domain.FlightDb;
using Repository.Interface;
using Repository.Implementation;
using Microsoft.AspNetCore.Mvc;
using Domain.Enum;
using Hangfire;
using HangfireBasicAuthenticationFilter;
using Domain.Model;
using Microsoft.AspNetCore.Identity;
using Services.IAmadeusServices;
using Services.AmadeusServices;
using Services.Implementation;
using Services.Interface;
using Domain.DTO.Response;
using Domain.Common;
using Microsoft.OpenApi.Models;
using Stripe;
using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.FileProviders;
using FlightBooking.Common;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddCors(options =>
//    options.AddDefaultPolicy(builder =>
//          builder.WithOrigins("https://wonderful-mushroom-0b0a7f91e.5.azurestaticapps.net",
//          "https://wonderful-mushroom-0b0a7f91e-preview.westus2.5.azurestaticapps.net",
//          "https://mango-meadow-0787e0d1e-productionapploc.westus2.3.azurestaticapps.net",
//          "https://mango-meadow-0787e0d1e.3.azurestaticapps.net",
//          "https://agreeable-smoke-0d36c780f.5.azurestaticapps.net", "http://localhost:4200")
//            .AllowAnyHeader()
//            .AllowAnyMethod()));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});


// Add services to the container.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        return new BadRequestObjectResult(new ResponseModel
        {
            Status = Status.Warning,
            Message = "Validation errors occurred.",
            Data = errors
        });
    };
});

var connectionString = builder.Configuration.GetConnectionString("SQLConnectionString");
builder.Services.AddDbContext<FlightDbContext>(option => option.UseSqlServer(connectionString));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));

builder.Services.AddDbContext<FlightDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SQLConnectionString"))
           .EnableSensitiveDataLogging() // optional but useful
           .LogTo(Console.WriteLine, LogLevel.Information); // shows detailed EF logs
});

#region Amadeus Services
builder.Services.AddScoped<IFlightBookingEngineService, FlightBookingEngineService>();
builder.Services.AddScoped<IFlightInspirationService, FlightInspirationService>();
builder.Services.AddScoped<IAirportService, AirportService>();
builder.Services.AddScoped<IAirlineService, AirlineService>();
builder.Services.AddScoped<IFlightSeatMapService, FlightSeatMapService>();

#endregion


#region Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddScoped<ITwilioSmsService, TwilioSmsService>();
builder.Services.AddScoped<IStripeService, StripeService>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<EmailSettings>();
builder.Services.AddScoped<IBookingHistoryService, BookingHistoryService>();
builder.Services.AddScoped<ITravelerService, TravelerService>();
builder.Services.AddScoped<IAdminPaymentHistoryService, AdminPaymentHistoryService>();
builder.Services.AddScoped<IAppConfigurationService, AppConfigurationService>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IReferenceDataService, ReferenceDataService>();
builder.Services.Configure<GeoLocationOptions>(
    builder.Configuration.GetSection("GeoLocation"));

builder.Services.AddHttpClient(); // for HttpClient

#endregion


#region Repositories
builder.Services.AddScoped<IPaymentTransactionsRepository, PaymentTransactionsRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAirLinesMastersRepository, AirLinesMastersRepository>();
builder.Services.AddScoped<IFlightOrdersRepository, FlightOrdersRepository>();
builder.Services.AddScoped<IFlightOfferRepository, FlightOfferRepository>();
builder.Services.AddScoped<ISegmentRepository, SegmentRepository>();
builder.Services.AddScoped<IRoleRepository,RoleRepository> ();
builder.Services.AddScoped<ITravelerFlightOrderMapperRepository, TravelerFlightOrderMapperRepository>();
builder.Services.AddScoped<ITravelerRepository, TravelerRepository>();
builder.Services.AddScoped<IConfigTaxRepository,ConfigTaxRepository>();
builder.Services.AddScoped<ICityMasterRepository, CityMasterRepository>();
builder.Services.AddScoped<IAppConfigurationRepository, AppConfigurationRepository>();
#endregion
builder.Services.AddIdentity<User, Role>(opt =>
{
    opt.Password.RequiredLength = 7;
    opt.Password.RequireDigit = false;
    opt.Password.RequireUppercase = false;
    opt.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<FlightDbContext>()
    .AddDefaultTokenProviders();
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
    options.TokenLifespan = TimeSpan.FromMinutes(140));


builder.Services.AddAuthentication(opt =>
{

    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})

    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration.GetValue<string>("JWT:Issuer"),
            ValidAudience = builder.Configuration.GetValue<string>("JWT:Audience"),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("JWT:SecretKey"))),
            ClockSkew = TimeSpan.Zero
        };
    });


builder.Services.AddScoped<SignInManager<User>>();


builder.Services.AddControllers().AddNewtonsoftJson();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "GuaranteedFlight", Version = "v1", Description = "This application for GuaranteedFlight" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please insert token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {

               {
                  new OpenApiSecurityScheme
                  {
                     Reference= new OpenApiReference
                     {
                        Type=ReferenceType.SecurityScheme,
                        Id="Bearer"
                     }
                  },
                  new string[]{}
               }
                  });

});

#region Hangfire Job Scheduling
// Implement hangfire for job scheduling
builder.Services.AddHangfire((sp, config) =>
{
    config.UseSqlServerStorage(connectionString);
});

builder.Services.AddHangfireServer();
#endregion

#region Logger
// Logger Configration
Log.Logger = new LoggerConfiguration().
MinimumLevel.Information().
    WriteTo.File(Directory.GetCurrentDirectory() + $"\\AppData\\wwwroot\\LogFile\\Log__Output__.log", rollingInterval: RollingInterval.Hour, retainedFileCountLimit: 20,
        rollOnFileSizeLimit: true)
    .CreateLogger();

// Add this to use in build logger with serilog logger,
builder.Logging.AddSerilog();
//#endregion

var app = builder.Build();

app.UseCors();
//SendStartupEmail();

// Setting Credential globally of Amadeus 
Environment.SetEnvironmentVariable("AMADEUS_CLIENT_ID", app.Configuration.GetValue<string>("Amadeus:ApiKey"));
Environment.SetEnvironmentVariable("AMADEUS_CLIENT_SECRET", app.Configuration.GetValue<string>("Amadeus:ApiSecret"));

//app.UseMiddleware<OfflineMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHsts();
}



// Apply pending migrations automatically on startup
try
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<FlightDbContext>();
        db.Database.Migrate(); // Safe � creates DB and applies migrations
        Log.Warning("Database migration applied successfully.");
    }
}
catch (Exception ex)
{
    // Log the exception
    Log.Error(ex, "An error occurred while applying database migrations.");
    // Optional: rethrow or exit if you don't want the app to continue
}


app.UseDeveloperExceptionPage();


app.UseRouting();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

SeedData.EnsureSeedData(app.Services).Wait();

app.UseHttpsRedirection();

app.UseStaticFiles();

#region assests
// Add custom static file provider for /assets
var assetsPath = Path.Combine(Directory.GetCurrentDirectory(), "AppData", "wwwroot", "assets");

try
{
    if (Directory.Exists(assetsPath))
    {
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(assetsPath),
            RequestPath = "/assets"
        });
    }
    else
    {
        Console.WriteLine($"Assets directory not found: {assetsPath}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error setting up static file provider: {ex.Message}");
    // Optional: log or handle the error
}
#endregion

app.UseAuthentication();
app.MapControllers();


#region Schedule Hangfire recurring job
app.UseHangfireServer();

// Hangfire Dashboard configuration
app.UseHangfireDashboard("/Flightbooking/HangfireDashboard", new DashboardOptions
{
    DashboardTitle = "HangFire jobs for flights booking",
    DarkModeEnabled = true,
    DisplayStorageConnectionString = true,
    Authorization = new[]
   {
       new HangfireCustomBasicAuthenticationFilter
       {
          User =app.Configuration.GetValue<string>("Hangfire:Username"),
          Pass = app.Configuration.GetValue<string>("Hangfire:Password")
       }
   }
});

// This job will trigger every midnight based on the server's time.
RecurringJob.AddOrUpdate<IAirlineService>(x => x.FetchAirlineList(), "0 0 0 1 * ?");
RecurringJob.AddOrUpdate<IAirlineService>(x => x.FetchCityList(), "0 0 0 1 * ?");
#endregion

app.Run();

#endregion
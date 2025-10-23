using Domain.Identity.Roles;
using Domain.Identity.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SqlServ4r.EntityFramework;
using System.Text;
using Telegram.Bot;
using WebApi;
using WebApi.Middlewares;
using WebApi.Services;

// Top-level statements first
var builder = WebApplication.CreateBuilder(args);

// Add logging for Autofac
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Host.UseAutofac();
builder.Services.AddApplication<MyModule>();

// Add AutoMapper configuration
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Add services to the container.

builder.Services.AddControllers().AddNewtonsoftJson();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// Cấu hình Swagger với phiên bản OpenAPI 3.0.0
builder.Services.AddSwaggerGen(c =>
{
    // Đặt phiên bản OpenAPI cho Swagger Doc
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Example API", 
        Version = "v1",
        Description = "An example API with Swagger",
        Contact = new OpenApiContact
        {
            Name = "Support Team",
            Email = "support@example.com"
        }
    });

    // Thêm bộ lọc tùy chỉnh để đảm bảo phiên bản OpenAPI đúng
    c.DocumentFilter<OpenApiDocumentFilter>();

    // Tùy chỉnh tài liệu OpenAPI 
    c.CustomSchemaIds(type => type.FullName);

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
   
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});

// Thêm hỗ trợ Newtonsoft.Json cho Swagger
builder.Services.AddSwaggerGenNewtonsoftSupport();

builder.Services.AddDbContext<DreamContext>(options =>
{
    options.UseMySql(builder.Configuration.GetConnectionString("MyApp"), 
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MyApp")), 
        b => {
            b.MigrationsAssembly("WebApi");
            b.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
            b.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
        });
    options.EnableDetailedErrors();
    options.EnableSensitiveDataLogging();
});


builder.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<DreamContext>()
    .AddDefaultTokenProviders();


builder.Services.AddCors(options => options.AddPolicy("ApiCorsPolicy", opt =>
{
  //1 địa chỉ bất kì
  opt.WithOrigins(builder.Configuration.GetSection("Cors").Get<string[]>())
    .AllowAnyHeader()
    .AllowAnyMethod()
    .SetIsOriginAllowed((host) => true)
    .AllowCredentials();
}));

builder.Services.Configure<MinioSettings>(builder.Configuration.GetSection("Minio"));
builder.Services.AddSingleton<MinioService>();


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey
            (Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero
    };
});



builder.Services.Configure<IdentityOptions> (options => {
    // set up Password
    options.Password.RequireDigit = false; // Không bắt phải có số
    options.Password.RequireLowercase = false; // Không bắt phải có chữ thường
    options.Password.RequireNonAlphanumeric = false; // Không bắt ký tự đặc biệt
    options.Password.RequireUppercase = false; // Không bắt buộc chữ in
    options.Password.RequiredLength = 3; // Số ký tự tối thiểu của password
    options.Password.RequiredUniqueChars = 0; // Số ký tự riêng biệt

    // Cấu hình Lockout - khóa user
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes (5); // Khóa 5 phút
    options.Lockout.MaxFailedAccessAttempts = 5; // Thất bại 5 lầ thì khóa
    options.Lockout.AllowedForNewUsers = true;

    // Cấu hình về User.
    options.User.AllowedUserNameCharacters = // các ký tự đặt tên user
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = false;  // Email là duy nhất
    
    // configure login
    options.SignIn.RequireConfirmedEmail = false;            // Cấu hình xác thực địa chỉ email (email phải tồn tại)
    options.SignIn.RequireConfirmedPhoneNumber = false;     // Xác thực số điện thoại

});



// Configure bot settings
var botConfiguration = builder.Configuration.GetSection("BotConfiguration").Get<BotConfiguration>();
if (botConfiguration == null)
    throw new ArgumentNullException(nameof(botConfiguration));

// Register Telegram Bot Client
builder.Services.AddHttpClient("telegram_bot_client")
    .AddTypedClient<ITelegramBotClient>((httpClient, sp) =>
    {
        return new TelegramBotClient(botConfiguration.BotToken, httpClient);
    });



var app = builder.Build();

// Configure the HTTP request pipeline.

    if (builder.Configuration["Enable:Swagger"] == "True")
    {
        app.UseSwagger(c => {
            c.SerializeAsV2 = false;
            
            // Sửa đổi JSON trực tiếp
            c.PreSerializeFilters.Add((swaggerDoc, httpReq) => {
                // Thêm trường openapi tường minh
                var openApiObject = new Dictionary<string, object>
                {
                    ["openapi"] = "3.0.0",
                    ["info"] = swaggerDoc.Info,
                    ["paths"] = swaggerDoc.Paths,
                    ["components"] = swaggerDoc.Components,
                    ["servers"] = swaggerDoc.Servers,
                    ["security"] = swaggerDoc.SecurityRequirements
                };

                // Gán thuộc tính trực tiếp
                var props = typeof(Microsoft.OpenApi.Models.OpenApiDocument).GetProperties();
                foreach (var prop in props)
                {
                    if (prop.Name == "OpenApi")
                    {
                        prop.SetValue(swaggerDoc, "3.0.0");
                        break;
                    }
                }
            });
        });
        
        app.UseSwaggerUI(c => {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Example API v1");
            c.RoutePrefix = "swagger";
        });
    }
  


app.UseHttpsRedirection();
app.UseCors("ApiCorsPolicy");

// Cấu hình cho thư mục wwwroot
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot")),
    RequestPath = "/StaticFiles"
});


app.UseMiddleware<GlobalErrorHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AppHistoryMiddleware>();

app.MapControllers();


app.Run();

// Define OpenApiDocumentFilter class after all top-level statements
public class OpenApiDocumentFilter : Swashbuckle.AspNetCore.SwaggerGen.IDocumentFilter
{
    public void Apply(Microsoft.OpenApi.Models.OpenApiDocument swaggerDoc, Swashbuckle.AspNetCore.SwaggerGen.DocumentFilterContext context)
    {
        // Đặt phiên bản OpenAPI
        swaggerDoc.Info.Version = "3.0.0";
        swaggerDoc.Info.Title = "Example API";
        swaggerDoc.Info.Description = "An example API with OpenAPI 3.0.0";
    }
}
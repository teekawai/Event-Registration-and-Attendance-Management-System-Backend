using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SEvent.Common.Auth;
using SEvent.Common.Health;
using SEvent.Common.Json;
using SEvent.Middleware;
using SEvent.Models;
using SEvent.Models.Seed;
using SEvent.Repositories.Attendance;
using SEvent.Repositories.Categories;
using SEvent.Repositories.Certificates;
using SEvent.Repositories.Events;
using SEvent.Repositories.Feedbacks;
using SEvent.Repositories.Registrations;
using SEvent.Repositories.Reports;
using SEvent.Repositories.Sessions;
using SEvent.Repositories.Staffing;
using SEvent.Repositories.Users;
using SEvent.Repositories.Venues;
using SEvent.Repositories.Xml;
using SEvent.Services.Attendance;
using SEvent.Services.Auth;
using SEvent.Services.Categories;
using SEvent.Services.Certificates;
using SEvent.Services.Events;
using SEvent.Services.Feedbacks;
using SEvent.Services.Registrations;
using SEvent.Services.Reports;
using SEvent.Services.Sessions;
using SEvent.Services.Staffing;
using SEvent.Services.Users;
using SEvent.Services.Venues;
using SEvent.Services.Xml;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers(options =>
        // DTO tự khai báo [Required] kèm thông báo tiếng Việt, không dùng [Required] ngầm tiếng Anh
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJsonOptions(options =>
    {
        // api-contract.md mục 1.3: enum dạng chuỗi, thời gian ISO 8601 có offset, trả UTC
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.Converters.Add(new UtcDateTimeOffsetConverter());
    });

// api-contract.md mục 1.4: mọi lỗi trả ProblemDetails có code/errors/traceId
builder.Services.AddAppProblemDetails();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<ISessionService, SessionService>();

// Chuỗi kết nối lấy từ user-secrets (local) hoặc biến môi trường ConnectionStrings__Default (deploy)
builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlServer(builder.Configuration.GetConnectionString("Default"))
    .UseSnakeCaseNamingConvention());
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    // Adds the "Authorize" button for JWT in Swagger UI
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };
        document.Security = [new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", document)] = [] }];
        return Task.CompletedTask;
    });
});

// Một nguồn cấu hình JWT cho cả TokenService (tạo token) và JwtBearer (kiểm tra token)
var jwt = builder.Configuration.GetSection(JwtOptions.Section);
var jwtOptions = jwt.Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrEmpty(jwtOptions.Key))
{
    throw new InvalidOperationException("Missing config: Jwt:Key");
}

// HS256 cần khóa ≥ 256 bit; khóa ngắn hơn chỉ lỗi khi ký token (login trả 500), nên báo ngay lúc khởi động
if (Encoding.UTF8.GetByteCount(jwtOptions.Key) < JwtOptions.MinKeyBytes)
{
    throw new InvalidOperationException($"Config Jwt:Key must be at least {JwtOptions.MinKeyBytes} bytes");
}

builder.Services.Configure<JwtOptions>(jwt);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Giữ tên claim JWT gốc (sub, role...) thay vì map sang ClaimTypes dài của .NET
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = JwtClaimNames.Name,
            RoleClaimType = JwtClaimNames.Role,
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddAuthRateLimiting(builder.Configuration);
builder.Services.AddTrustedProxyHeaders();

// Người dùng (#4–#6)
builder.Services.AddScoped<IUserService, UserService>();

// Staff và Speaker (#27–#32, #34)
builder.Services.AddScoped<IStaffingRepository, StaffingRepository>();
builder.Services.AddScoped<IStaffingService, StaffingService>();

// Điểm danh (#33, #41–#43)
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();

// Nhập/xuất XML (#50–#52)
builder.Services.AddScoped<IXmlRepository, XmlRepository>();
builder.Services.AddScoped<IRegistrationXmlService, RegistrationXmlService>();

// Đăng ký và danh sách chờ (#35–#40)
builder.Services.AddScoped<IRegistrationRepository, RegistrationRepository>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();

// Đánh giá (#44, #45)
builder.Services.AddScoped<IFeedbackRepository, FeedbackRepository>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();

// Chứng nhận (#46–#49)
builder.Services.AddScoped<ICertificateRepository, CertificateRepository>();
builder.Services.AddScoped<ICertificateService, CertificateService>();

// NFR-08: dữ liệu demo, chạy bằng `dotnet run -- --seed`
builder.Services.AddScoped<DemoSeeder>();

// Loại sự kiện (#7–#10)
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Địa điểm (#11–#15)
builder.Services.AddScoped<IVenueRepository, VenueRepository>();
builder.Services.AddScoped<IVenueService, VenueService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
        .AllowAnyHeader()
        .AllowAnyMethod());
});

// Báo cáo (#53–#56)
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();

// Kiểm tra sau deploy: GET /health (API + kết nối DB)
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");

var app = builder.Build();

// NFR-08: `--seed` nạp dữ liệu demo vào DB trống rồi thoát, không mở cổng HTTP
if (args.Contains("--seed"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<DemoSeeder>().SeedAsync(CancellationToken.None);
    return;
}

// Configure the HTTP request pipeline.
// #182: IP client từ X-Forwarded-For, chỉ tin proxy trong mạng private; chạy đầu tiên để mọi middleware thấy IP thật
app.UseTrustedProxyHeaders(app.Configuration);
app.UseExceptionHandler();
// 401/403/404... không có body thì cũng trả ProblemDetails
app.UseStatusCodePages();

// NFR-03: OpenAPI + Swagger UI bật ở mọi môi trường, kể cả bản deploy
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    // Đường dẫn tương đối để vẫn đúng khi API nằm sau reverse proxy có path base
    options.SwaggerEndpoint("../openapi/v1.json", "SEvent API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "SEvent API";
});

app.UseHttpsRedirection();

app.UseCors();

// #182: giới hạn tần suất login/register theo IP (endpoint gắn [EnableRateLimiting])
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();

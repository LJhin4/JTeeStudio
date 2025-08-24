using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TeeStudioAPI.Database.Context;
using TeeStudioAPI.Middlewares;
using TeeStudioAPI.Service.Implement;
using TeeStudioAPI.Service.Interface;
using TeeStudioAPI.Shared.AutoMapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Đăng ký DbContext sử dụng connection string từ cấu hình
builder.Services.AddDbContext<EComDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Đăng ký AuthService
builder.Services.AddScoped<IAuthService, AuthService>();

// Đăng ký EmailService
builder.Services.AddScoped<EmailService>();

// Đăng ký ImageService
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserDesignService, UserDesignService>();
builder.Services.AddScoped<IUserDesignElementService, UserDesignElementService>();

//// Đăng ký các AI Service nếu cần sử dụng DI
builder.Services.AddScoped<StabilityAIService>();
builder.Services.AddScoped<ExtensionService>();
builder.Services.AddScoped<OpenAIService>();
builder.Services.AddScoped<VertexAIService>();

// Đăng ký IHttpClientFactory
builder.Services.AddHttpClient();

// Đăng ký AutoMapper, chỉ định rõ profile từ project Shared
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TeeStudioAPI", Version = "v1" });

    // Thêm cấu hình xác thực JWT Bearer cho Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
}); ;

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseMiddleware<JwtAuthenticationMiddleware>();

app.UseAuthorization();
app.UseStaticFiles();

app.MapControllers();

app.Run();

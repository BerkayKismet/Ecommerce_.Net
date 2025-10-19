using ecommerce.Catalog.Services.AboutServices;
using ecommerce.Catalog.Services.CategoryServices;
using ecommerce.Catalog.Services.EventServices;
using ecommerce.Catalog.Services.ProductDetailService;
using ecommerce.Catalog.Services.ProductImageService;
using ecommerce.Catalog.Services.ProductService;
using ecommerce.Catalog.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// JWT Authentication yap�land�rmas�
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.Authority = builder.Configuration["IdentityServerUrl"];
        opt.Audience = "ResourceCatalog";
        // Production ortamında HTTPS zorunlu! Development için false
        opt.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    });

// Yetkilendirme politikalar�n� ekle
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CatalogReadPermission", policy =>
        policy.RequireClaim("scope", "CatalogReadPermission"));

    options.AddPolicy("CatalogFullPermission", policy =>
        policy.RequireClaim("scope", "CatalogFullPermission"));
});

// Servisleri ekleyin
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductDetailService, ProductDetailService>();
builder.Services.AddScoped<IProductImageService, ProductImageService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IAboutService, AboutService>();

// AutoMapper yap�land�rmas�
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

// Veritaban� ayarlar�n� yap�land�rma
builder.Services.Configure<DatabaseSettings>(builder.Configuration.GetSection("DatabaseSettings"));
builder.Services.AddScoped<IDatabaseSettings>(sp =>
{
    return sp.GetRequiredService<IOptions<DatabaseSettings>>().Value;
});

// Controller'lar� ekleyin
builder.Services.AddControllers();

// CORS yapılandırması
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", corsBuilder =>
    {
        var allowedOrigins = builder.Configuration.GetSection("AllowedCorsOrigins").Get<string[]>();
        
        if (builder.Environment.IsDevelopment() || allowedOrigins == null || allowedOrigins.Length == 0)
        {
            // Development: Herkese açık
            corsBuilder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
        }
        else
        {
            // Production: Sadece belirlenen origin'lere
            corsBuilder.WithOrigins(allowedOrigins)
                       .AllowAnyMethod()
                       .AllowAnyHeader()
                       .AllowCredentials();
        }
    });
});

// Health Check
builder.Services.AddHealthChecks();

// Swagger yap�land�rmas�
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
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
});

var app = builder.Build();

// Swagger UI ve JWT do�rulamas� i�in middleware 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS
app.UseCors("AllowAll");

// Kimlik do�rulama ve yetkilendirme middleware
app.UseAuthentication();
app.UseAuthorization();

// Health Check endpoint
app.MapHealthChecks("/health");

app.MapControllers();

app.Run();

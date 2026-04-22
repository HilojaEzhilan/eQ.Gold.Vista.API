using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Handlers;
using eQ.Gold.Vista.API.Logger;
using eQ.Gold.Vista.API.Repositories;
using eQ.Gold.Vista.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var dbConfiguration = new ConfigurationBuilder()
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json")
    .Build();

// Add services to the container.

//builder.Services.AddControllers();
//  .AddNewtonsoftJson(options =>
//   {
//       options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
//   });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle


//configure repositories

builder.Services.AddScoped<IProductGroupRepository, ProductGroupRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IMeasurementRepository, MeasurementRepository>();
builder.Services.AddScoped<ITaxGroupRepository, TaxGroupRepository>();
builder.Services.AddScoped<ITaxRepository, TaxRepository>();
builder.Services.AddScoped<ITaxTemplateRepository, TaxTemplateRepository>();
builder.Services.AddScoped<IInwardRepository, InwardRepository>();
builder.Services.AddScoped<ISalesRepository, salesRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();
builder.Services.AddScoped<IUserRoleMappingRepository, UserRoleMappingRepository>();
builder.Services.AddScoped<IPartyRepository, PartyRepository>();
builder.Services.AddScoped<IPartyTypeRepository, PartyTypeRepository>();
builder.Services.AddScoped<IOutwardRepository, OutwardRepository>();



//configure services
builder.Services.AddScoped<IProductGroupService, ProductGroupService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IMeasurementService, MeasurementService>();
builder.Services.AddScoped<ITaxGroupService, TaxGroupService>();
builder.Services.AddScoped<ITaxService, TaxService>();
builder.Services.AddScoped<ITaxTemplateService, TaxTemplateService>();
builder.Services.AddScoped<IInwardService, InwardService>();
builder.Services.AddScoped<ISalesService, salesService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IPartyService, PartyService>();
builder.Services.AddScoped<IPartyTypeService, PartyTypeService>();
builder.Services.AddScoped<IOutwardService, OutwardService>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<NotFoundExceptionHandler>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddSwaggerGen();

var dbConnectionString = dbConfiguration.GetConnectionString("SqlServerConnection");
builder.Services.AddDbContext<GoldVistaDbContext>(opt => opt.UseSqlServer(dbConnectionString));

// Define a CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

}

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.UseMiddleware<ApiLoggingMiddleware>();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseExceptionHandler();
app.UseEndpoints(endpoints => endpoints.MapControllers());

app.Run();

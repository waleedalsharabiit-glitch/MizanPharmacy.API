var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();


// سطرين التسجيل - Dependency Injection
// معناها: لما أي Controller يطلب SupplierService، اعطيه نسخة جديدة
// ولما أي Service يطلب SupplierRepository، اعطيه نسخة جديدة
builder.Services.AddScoped<MizanPharmacy.API.Repositories.SupplierRepository>();
builder.Services.AddScoped<MizanPharmacy.API.Services.SupplierService>();


builder.Services.AddScoped<MizanPharmacy.API.Repositories.CustomerRepository>();
builder.Services.AddScoped<MizanPharmacy.API.Services.CustomerService>();

builder.Services.AddScoped<MizanPharmacy.API.Repositories.MedicineRepository>();
builder.Services.AddScoped<MizanPharmacy.API.Services.MedicineService>();

// builder.Services.AddScoped<MizanPharmacy.API.Repositories.PosRepository>();
// builder.Services.AddScoped<MizanPharmacy.API.Services.PosService>();


builder.Services.AddScoped<MizanPharmacy.API.Repositories.UserRepository>();
builder.Services.AddScoped<MizanPharmacy.API.Services.UserService>();


// builder.Services.AddScoped<MizanPharmacy.API.Repositories.DashboardRepository>();
// builder.Services.AddScoped<MizanPharmacy.API.Services.DashboardService>();

// builder.Services.AddScoped<MizanPharmacy.API.Repositories.PurchasesRepository>();
// builder.Services.AddScoped<MizanPharmacy.API.Services.PurchasesService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
}
app.UseMiddleware<MizanPharmacy.API.Middleware.ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
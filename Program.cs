var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// سطرين التسجيل - Dependency Injection
// معناها: لما أي Controller يطلب SupplierService، اعطيه نسخة جديدة
// ولما أي Service يطلب SupplierRepository، اعطيه نسخة جديدة
builder.Services.AddScoped<MizanPharmacy.API.Repositories.SupplierRepository>();
builder.Services.AddScoped<MizanPharmacy.API.Services.SupplierService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
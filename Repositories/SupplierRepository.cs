// Repository حقيقي - يقرأ من جدول Suppliers في قاعدة Pharmacy
// الأعمدة الحقيقية: SupplierID, SupplierName, Phone, Address, Email

using Microsoft.Data.SqlClient;
using MizanPharmacy.API.DTOs;

namespace MizanPharmacy.API.Repositories
{
    public class SupplierRepository
    {
        private readonly string _connectionString;

        public SupplierRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PharmacyDB")
                ?? throw new InvalidOperationException("Connection string 'PharmacyDB' not found.");
        }

        // جلب كل الموردين من القاعدة الحقيقية
        public List<SupplierDto> GetAll()
        {
            var suppliers = new List<SupplierDto>();

            using var connection = new SqlConnection(_connectionString);

            // هنا استخدمنا الاسماء الحقيقية من قاعدتك
            // SupplierID as Id, SupplierName as Name عشان نطابق الـ DTO
            using var command = new SqlCommand(
                "SELECT SupplierID, SupplierName, Phone, Address, Email FROM Suppliers",
                connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                suppliers.Add(new SupplierDto
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Phone = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Address = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    Email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                });
            }

            return suppliers;
        }

        // جلب مورد واحد برقمه الحقيقي SupplierID
        public SupplierDto? GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            using var command = new SqlCommand(
                "SELECT SupplierID, SupplierName, Phone, Address, Email FROM Suppliers WHERE SupplierID = @Id",
                connection);

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new SupplierDto
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Phone = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Address = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    Email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                };
            }

            return null;
        }
    }
}
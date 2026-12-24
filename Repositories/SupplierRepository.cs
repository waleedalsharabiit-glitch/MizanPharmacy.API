// Repository حقيقي - يقرأ من جدول Suppliers في قاعدة Pharmacy
// الأعمدة الحقيقية: SupplierID, SupplierName, Phone, Address, Email
// Repository - الآن يستخدم Stored Procedures فقط
// ما فيه أي كود SQL مباشر في C#
// كل الاستعلامات موجودة في قاعدة البيانات

using System.Data;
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

        // دالة مساعدة: تحول صف من القاعدة إلى SupplierDto
        // عشان ما نكرر نفس الكود 4 مرات
        private SupplierDto? MapFromReader(SqlDataReader reader)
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

        // GET_ALL_SUPPLIERS
        public async Task<List<SupplierDto>> GetAll()
        {
            var suppliers = new List<SupplierDto>();
            using var connection = new SqlConnection(_connectionString);

            // هنا الفرق: CommandType = StoredProcedure
            // واسم الأمر هو اسم الإجراء فقط
            using var command = new SqlCommand("GET_ALL_SUPPLIERS", connection);
            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();
            using var reader =await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                suppliers.Add(MapFromReader(reader));
            }
            return suppliers;
        }

        // GET_SUPPLIER_BY_ID
        public async Task<SupplierDto?> GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("GET_SUPPLIER_BY_ID", connection);
            command.CommandType = CommandType.StoredProcedure;

            // اسم البارامتر لازم يطابق اسم البارامتر في الإجراء @SupplierID
            command.Parameters.AddWithValue("@SupplierID", id);

            await connection.OpenAsync();
            using var reader =await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return MapFromReader(reader);

            return null;
        }

        // ADD_SUPPLIER
        public async Task<int> Add(SupplierDto supplier)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("ADD_SUPPLIER", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@SupplierName", supplier.Name);
            command.Parameters.AddWithValue("@Phone", supplier.Phone);
            command.Parameters.AddWithValue("@Address", supplier.Address);
            command.Parameters.AddWithValue("@Email", supplier.Email);

            await connection.OpenAsync();
            return (int)await command.ExecuteScalarAsync()!;
        }


        // UPDATE_SUPPLIER
        public async Task<bool> Update(int id, SupplierDto supplier)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("UPDATE_SUPPLIER", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@SupplierID", id);
            command.Parameters.AddWithValue("@SupplierName", supplier.Name);
            command.Parameters.AddWithValue("@Phone", supplier.Phone);
            command.Parameters.AddWithValue("@Address", supplier.Address);
            command.Parameters.AddWithValue("@Email", supplier.Email);
            

            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync() > 0;
        }

        // DELETE_SUPPLIER
        public async Task<bool> Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("DELETE_SUPPLIER", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@SupplierID", id);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync() > 0;
        }

        // SEARCH_SUPPLIERS
        public async Task<List<SupplierDto>> Search(string searchText)
        {
            var suppliers = new List<SupplierDto>();
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SEARCH_SUPPLIERS", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@SearchText", searchText);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                suppliers.Add(MapFromReader(reader));
            }
            return suppliers;
        }
    }
}
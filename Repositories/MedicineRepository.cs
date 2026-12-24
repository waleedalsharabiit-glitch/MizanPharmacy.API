using System.Data;
using System.Reflection.Metadata.Ecma335;
using Microsoft.Data.SqlClient;
using MizanPharmacy.API.DTOs;

namespace MizanPharmacy.API.Repositories
{
    public class MedicineRepository
    {
        private readonly string _connection;
        public MedicineRepository(IConfiguration configuration)
        {
           _connection = configuration.GetConnectionString("PharmacyDB")
                ?? throw new InvalidOperationException("Connection string 'PharmacyDB' not found.");
        }

        private MedicineDto MapFromReader(SqlDataReader reader)
        {
            return new MedicineDto
            {
                MedicineID=reader.GetInt32(0),
                MedicineName=reader.GetString(1),
                Barcode=reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                CategoryID=reader.IsDBNull(3) ? 0:reader.GetInt32(3),
                SupplierID=reader.IsDBNull(4)? 0:reader.GetInt32(4),
                Price=reader.GetDecimal(5),
                CostPrice=reader.GetDecimal(6),
                Quantity=reader.GetInt32(7),
                ExpiryDate=reader.GetDateTime(8),
                MinQuantity=reader.GetInt32(9)
            };
        }

        public async Task<List<MedicineDto>> Get_ALL_Medicines()
        {
                var list=new List<MedicineDto>();
                using var conn=new SqlConnection(_connection);
                using var cmd=new SqlCommand("GET_ALL_MEDICINE",conn);
                cmd.CommandType=CommandType.StoredProcedure;
                await conn.OpenAsync();
                using var reader=await cmd.ExecuteReaderAsync();
                while(await reader.ReadAsync())
            {
                list.Add(MapFromReader(reader));
            }
            return list;
        }

        public async Task<MedicineDto> GetMedicineById(int id)
        {
            using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("GET_MEDICINE_DETAILES",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            await conn.OpenAsync();
            using var reader=await cmd.ExecuteReaderAsync();
            if(await reader.ReadAsync())
            {
                return MapFromReader(reader);
            }
            return null;
        }

        public async Task<bool> Update_Medicine(int id,MedicineDto medicine)
        {
             using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("UPDATE_MEDICINES",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineID",id);
            cmd.Parameters.AddWithValue("@MedicineName",medicine.MedicineName);
            cmd.Parameters.AddWithValue("@Barcode",medicine.Barcode);
            cmd.Parameters.AddWithValue("@CategoryID",medicine.CategoryID);
            cmd.Parameters.AddWithValue("@SupplierID",medicine.SupplierID);
            cmd.Parameters.AddWithValue("@Price",medicine.Price);
            cmd.Parameters.AddWithValue("@CostPrice",medicine.CostPrice);
            cmd.Parameters.AddWithValue("@Quantity",medicine.Quantity);
            cmd.Parameters.AddWithValue("@ExpiryDate",medicine.ExpiryDate);
            cmd.Parameters.AddWithValue("@MinQuantity",medicine.MinQuantity);

            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync()>0;
        }

        public async Task<bool> Delete(int id)
        {
            using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("DELETE_MEDICINES",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineID",id);
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync()>0;
        }

        public async Task<int> AddMedicine(MedicineDto medicine)
        {
            using var conn=new SqlConnection(_connection);
          using var cmd=new SqlCommand("ADD_MEDICINES",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineName",medicine.MedicineName);
            cmd.Parameters.AddWithValue("@Barcode",medicine.Barcode);
            cmd.Parameters.AddWithValue("@CategoryID",medicine.CategoryID);
            cmd.Parameters.AddWithValue("@SupplierID",medicine.SupplierID);
            cmd.Parameters.AddWithValue("@Price",medicine.Price);
            cmd.Parameters.AddWithValue("@CostPrice",medicine.CostPrice);
            cmd.Parameters.AddWithValue("@Quantity",medicine.Quantity);
            cmd.Parameters.AddWithValue("@ExpiryDate",medicine.ExpiryDate);
            cmd.Parameters.AddWithValue("@MinQuantity",medicine.MinQuantity);
            var outId=new SqlParameter("@NewId",SqlDbType.Int);
            outId.Direction=ParameterDirection.Output;
            cmd.Parameters.Add(outId);
            conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            return (int)outId.Value;
        }

   public async Task<List<MedicineDto>> Search(string text)
   {
    var list = new List<MedicineDto>();
    using var conn = new SqlConnection(_connection); // لازم _connection
    using var cmd = new SqlCommand("SEARCH_MEDICINES", conn);
    cmd.CommandType = CommandType.StoredProcedure;
    cmd.Parameters.AddWithValue("@SearchText", text); // text مو conn
    await conn.OpenAsync();
    using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        list.Add(MapFromReader(reader));
    }
    return list;
   }

    }

}

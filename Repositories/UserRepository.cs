
using System.Data;
using Microsoft.Data.SqlClient;
using MizanPharmacy.API.DTOs;

namespace MizanPharmacy.API.Repositories
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PharmacyDB")
                ?? throw new InvalidOperationException("Connection string 'PharmacyDB' not found.");
        }

       private UserDto UserFromReader(SqlDataReader reader)
       {
         return new UserDto
         {
        UserID = (int)reader["UserID"],
        FullName = reader["FullName"]?.ToString() ?? "",
        Username = reader["Username"]?.ToString() ?? "",
        Role = reader["Role"]?.ToString() ?? "Cashier",
        Phone = reader["Phone"]?.ToString() ?? "",
        IsActive = (bool)reader["IsActive"],
        };
        }

        public async Task<List<UserDto>> GetAllUsers()
        {
            var list = new List<UserDto>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GET_ALL_USERS", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(UserFromReader(reader));
            }
            return list;
        }

        public async Task<UserDto?> GetUserById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GET_USER_BY_ID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", id);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return UserFromReader(reader);
            return null;
        }

      public async Task<int> AddUser(UserDto user)
{
    using var conn = new SqlConnection(_connectionString);
    using var cmd = new SqlCommand("ADD_USER", conn);
    cmd.CommandType = CommandType.StoredProcedure;
    cmd.Parameters.AddWithValue("@FullName", user.FullName);
    cmd.Parameters.AddWithValue("@Username", user.Username);
    cmd.Parameters.AddWithValue("@PasswordHash", user.Password); // صححته لك
    cmd.Parameters.AddWithValue("@Role", user.Role);
    cmd.Parameters.AddWithValue("@Phone", user.Phone);
    // حذفت @IsActive لأنه مو موجود في الـ Procedure

    var outputId = new SqlParameter("@newId", SqlDbType.Int); // صححته لك، small n
    outputId.Direction = ParameterDirection.Output;
    cmd.Parameters.Add(outputId);

    await conn.OpenAsync();
    await cmd.ExecuteNonQueryAsync();
    return (int)outputId.Value;
}

        public async Task<bool> UpdateUser(int id, UserDto user)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UPDATE_USER", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", id);
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@Phone", user.Phone);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteUser(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE_USER", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", id);
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<UserDto?> GetUserByUsername(string name)
        {
           using  var conn=new SqlConnection(_connectionString);
           using var cmd=new SqlCommand("GET_USER_BY_UESRNAME",conn);
           cmd.CommandType=CommandType.StoredProcedure;
           cmd.Parameters.AddWithValue("@username",name);
           await conn.OpenAsync();
           using var reader=await cmd.ExecuteReaderAsync();
           if(await reader.ReadAsync())
            {
               return new UserDto
                {
                 UserID = (int)reader["UserID"],
                 FullName = reader["FullName"]?.ToString() ?? "",
                 Username = reader["Username"]?.ToString() ?? "",
                 Password=reader["PasswordHash"]?.ToString()??"",
                 Role = reader["Role"]?.ToString() ?? "Cashier",
                 Phone = reader["Phone"]?.ToString() ?? "",
                 IsActive = (bool)reader["IsActive"],
                };
            }
            return null;
        }




    }
}
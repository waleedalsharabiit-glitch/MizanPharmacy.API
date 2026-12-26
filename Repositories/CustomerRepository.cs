
using System.Data;
using Microsoft.Data.SqlClient;
using MizanPharmacy.API.DTOs;

namespace MizanPharmacy.API.Repositories
{
    public class CustomerRepository
    {
        private readonly string _connection;
        public CustomerRepository(IConfiguration configuration)
        {
            _connection = configuration.GetConnectionString("PharmacyDB")
                ?? throw new InvalidOperationException("Connection string 'PharmacyDB' not found.");
        }

        private CustomerDto MapFromReader(SqlDataReader reader)
        {
            return new CustomerDto
            {
                CustomerID=reader.GetInt32(0),
                CustomerName=reader.GetString(1),
                Phone=reader.IsDBNull(2)?string.Empty:reader.GetString(2),
                Address=reader.IsDBNull(3)?string.Empty:reader.GetString(3),
                CreatedAt=reader.GetDateTime(4),
                IsActive=reader.GetBoolean(5),
                InvoicesCount=reader.GetInt32(6),
                TotalPurchases=reader.GetDecimal(7),
                Balance=reader.GetDecimal(8),
                LastInvoiceDate=reader.GetDateTime(9),
                LastInvoiceNo=reader.GetString(10)

            };

        }
        public async Task<List<CustomerDto>> Get_All_Customers()
        {
            var customers=new List<CustomerDto>();
            using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("GET_ALL_CUSTOMERS",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            await conn.OpenAsync();
            using var reader=await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                customers.Add(MapFromReader(reader));
            }
            return customers;
        }


     public async Task<CustomerDto?> GetCustomerById(int id)
        {
            using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("GET_CUSTOMER_DETAILS",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CustomerID",id);
            await conn.OpenAsync();
            using var reader=await cmd.ExecuteReaderAsync();
            if(await reader.ReadAsync())
            return MapFromReader(reader);
            return null;
        }

        
        public async Task<int> Add_Customer(CustomerDto customer)
        {
            using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("ADD_SUPPLIERS",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CustomerName",customer.CustomerName);
            cmd.Parameters.AddWithValue("@CustomerPhone",customer.Phone);
            cmd.Parameters.AddWithValue("@CustomerAddress",customer.Address);
            cmd.Parameters.AddWithValue("@CreatedAt",customer.CreatedAt);
            await conn.OpenAsync();
            
            return (int)await cmd.ExecuteScalarAsync();
        }


        public async Task<List<CustomerDto>> Search(string text)
        {
            var customers=new List<CustomerDto>();
            using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("SEARCH_CUSTOMERS",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchText",text);
            using var reader=await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                customers.Add(MapFromReader(reader));
            }
            return customers;
        }





    public async Task<bool> UpdateCustomer(int id,CustomerDto customer)
        {
            using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("UPDATE_CUSTOMER",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CustomerID",id);
            cmd.Parameters.AddWithValue("@CustomerName",customer.CustomerName);
            cmd.Parameters.AddWithValue("@Phone",customer.Phone);
            cmd.Parameters.AddWithValue("@Address",customer.Address);

            await conn.OpenAsync();

            return await cmd.ExecuteNonQueryAsync()>0;

        }

        public async Task<bool> DeleteCustomer(int id)
        {
            using var conn=new SqlConnection(_connection);
            using var cmd=new SqlCommand("DELETE_CUSTOMER",conn);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@customerID",id);
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync()>0;
        }
    }
}
using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Repositories;
namespace MizanPharmacy.API.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _repository;

        public CustomerService(CustomerRepository repository)
        {
            _repository=repository;
        }

        public async Task<Result<List<CustomerDto>>> Get_All_Customers()
        {
            var response=await _repository.Get_All_Customers();
            return Result<List<CustomerDto>>.Success(response);
        }

        public async Task<Result<CustomerDto>> GetCustomer_By_Id(int id)
        {
            var result=await _repository.GetCustomer_By_Id(id);
            if(result==null)
            return Result<CustomerDto>.Fail("لايوجد هذا العميل");

            return Result<CustomerDto>.Success(result);
        }

        public async Task<Result<bool>> Update_Customer(int id,CustomerDto customer)
        {

            bool check=await _repository.Update_Customer(id,customer);
            if(!check)
            return Result<bool>.Fail("لم يتم التعديل");

            return Result<bool>.Success(check);

        }

        public async Task<Result<bool>> Delete(int id)
        {
           bool check=await _repository.Delete(id);
           if(!check)
           return Result<bool>.Fail("لم يتم الحذف");

           return Result<bool>.Success(check);
        }

        public async Task<Result<int>> Add_Customer(CustomerDto customer)
        {

            int newId=await _repository.Add_Customer(customer);
            if(newId<=0)
            return Result<int>.Fail("لم يتم اضافة العميل");

           
            return Result<int>.Success(newId);

        }

        public async Task<Result<List<CustomerDto>>> Search(string text)
        {
            if(string.IsNullOrWhiteSpace(text))
            return Result<List<CustomerDto>>.Fail("لايوجد نص للبحث");
            
           var result=await _repository.Search(text);
           return Result<List<CustomerDto>>.Success(result);

        }



    }
}
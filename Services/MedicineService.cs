using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Repositories;

namespace MizanPharmacy.API.Services
{
    public class MedicineService
    {
        private readonly MedicineRepository _repository;
        public MedicineService(MedicineRepository repository)
        {
            _repository=repository;
        }

        public async Task<Result<List<MedicineDto>>> Get_ALL_Medicines()
        {
            var medicines=await _repository.Get_ALL_Medicines();
            return Result<List<MedicineDto>>.Success(medicines);
            
        }

        public async Task<Result<MedicineDto?>> GetMedicineById(int id)
        {
            var response=await _repository.GetMedicineById(id);
            if(response==null)
            return Result<MedicineDto?>.Fail("هذا الدواء غير موجود");

            return Result<MedicineDto?>.Success(response);
        }

        public async Task<Result<bool>> Update_Medicine(int id,MedicineDto medicine)
        {
            if(medicine.Price<=0 || medicine.Price<=medicine.CostPrice)
            return Result<bool>.Fail("the price is not in negative");

            if(medicine.Quantity>=10000)
            return Result<bool>.Fail("الكمية غير معقولة");

            var check=await _repository.GetMedicineById(id);
            if(check==null)
            return Result<bool>.Fail("this medicine is not found");


            var result=await _repository.Update_Medicine(id,medicine);
            if(result==false)
            return Result<bool>.Fail("the updated is failed" );

            return Result<bool>.Success(result);

        }
        public async Task<Result<int>> AddMedicine(MedicineDto medicine)
        {
            if(string.IsNullOrWhiteSpace(medicine.MedicineName))
            return Result<int>.Fail("اسم الدواء مطلوب");

            if(medicine.Price<=medicine.CostPrice)
            return Result<int>.Fail("سعر البيع يكون اكبر من سعر الشراء ");

            if(medicine.Quantity<0)
            return Result<int>.Fail("الكمية لاتكون بالسالب");

            var result=await _repository.GetMedicineById(medicine.MedicineID);
            if (result!=null)
            return Result<int>.Fail("هذا الدواء موجود من قبل ");


            if (medicine.ExpiryDate <= DateTime.Now)
            return Result<int>.Fail("تاريخ الانتهاء منتهي");
    


            int newId=await _repository.AddMedicine(medicine);
            if(newId<=0)
            return Result<int>.Fail("لم تتم الاضافة");

            return Result<int>.Success(newId);


        }

 

        public async Task<Result<bool>> Delete(int id)
        {
            var check=await _repository.GetMedicineById(id);
            if(check==null)
            return Result<bool>.Fail("this medicine is not found");
            
            var result= await _repository.Delete(id);
            if(result==false)
            return Result<bool>.Fail("deleted not success");

            return Result<bool>.Success(result);


        }


    public async Task<Result<List<MedicineDto>>> Search(string text)
    {
    if (string.IsNullOrWhiteSpace(text))
        return Result<List<MedicineDto>>.Fail("اكتب كلمة للبحث");

    var result = await _repository.Search(text);
    return Result<List<MedicineDto>>.Success(result); // حتى لو فاضية، رجعها فاضية
    }
    }

}

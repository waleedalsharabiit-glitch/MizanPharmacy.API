// هذا الملف هو Service
// وظيفته: منطق العمل Business Logic
// هو الوسيط بين Controller و Repository
// مثال: لو أردنا نمنع إضافة مورد بدون اسم، أو نتحقق من رقم الجوال
// هذا التحقق يكون هنا، مو في Controller ولا في Repository
// الـ Controller يطلب من Service، والـ Service يطلب من Repository

using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Repositories;

namespace MizanPharmacy.API.Services
{
    public class SupplierService
    {
        // نحتفظ بنسخة من Repository عشان نستخدمه
        private readonly SupplierRepository _repository;

        // هذا هو Constructor
        // أول ما ينبني الـ Service، نعطيه Repository جاهز
        public SupplierService(SupplierRepository repository)
        {
            _repository = repository;
        }

        // دالة تجلب كل الموردين
        // الـ Controller بيطلبها من هنا
        public async Task<Result<List<SupplierDto>>> GetAll()
        {
           var result=await _repository.GetAll();
           return Result<List<SupplierDto>>.Success(result);
        }

        // دالة تجلب مورد واحد
        public async Task<Result<SupplierDto>> GetById(int id)
        {
          var result=await _repository.GetById(id);
          if(result==null)
          return Result<SupplierDto>.Fail("المورد هذا غير موجود");

          return Result<SupplierDto>.Success(result);
        }

        // إضافة مورد - ننادي Repository
public async Task<Result<int>> Add(SupplierDto supplier)
{
    var result=await _repository.Add(supplier);
    if(result<=0)
    return Result<int>.Fail("لم يتم اضافه المورد");

    return Result<int>.Success(result);
}

// تعديل مورد
public async Task<Result<bool>> Update(int id, SupplierDto supplier)
{
    var result=await _repository.Update(id, supplier);
    if(!result)
    return Result<bool>.Fail("لم يتم التعديل ");

    return Result<bool>.Success(result);

}


// حذف مورد
     public async Task<Result<bool>> Delete(int id)
        {
            var response=await _repository.GetById(id);
            if(response==null)
            return Result<bool>.Fail("هذا المورد غير موجود");
            var result=await _repository.Delete(id);
            if(!result)
            return Result<bool>.Fail("لم يتم الحذف");

            return Result<bool>.Success(result);

        }

      
      // البحث
      public async Task<Result<List<SupplierDto>>> Search(string SearchText)
        {
            if(string.IsNullOrWhiteSpace(SearchText))
            return Result<List<SupplierDto>>.Fail("searchText is not found");

            var result=await _repository.Search(SearchText);
            return Result<List<SupplierDto>>.Success(result);

        }
  
    }
}




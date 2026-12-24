using MizanPharmacy.API.DTOs;
using MizanPharmacy.API.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace MizanPharmacy.API.Services
{
    public class UserService
    {
        private readonly UserRepository _repository;

        public UserService(UserRepository repository)
        {
            _repository = repository;
        }

        private string HashPassword(string password)
        {
            // لا تخزن كلمة السر مثل ما هي، هذا خطر. خزن الهاش.
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        private Result<bool> Validate(UserDto dto, bool isNew)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                return Result<bool>.Fail("الاسم مطلوب");

            if (string.IsNullOrWhiteSpace(dto.Username))
                return Result<bool>.Fail("اسم المستخدم مطلوب");

            if (isNew && string.IsNullOrWhiteSpace(dto.Password))
                return Result<bool>.Fail("كلمة السر مطلوبة");

            if (!string.IsNullOrWhiteSpace(dto.Password) && dto.Password.Length < 6)
                return Result<bool>.Fail("كلمة السر لازم 6 أحرف على الأقل");

            if (dto.Role != "Admin" && dto.Role != "Cashier")
                return Result<bool>.Fail("الدور لازم يكون Admin أو Cashier");

            if (string.IsNullOrWhiteSpace(dto.Phone) || !dto.Phone.StartsWith("7") || dto.Phone.Length != 9)
                return Result<bool>.Fail("رقم الهاتف لازم يبدأ بـ 7 ويكون 9 أرقام");

            return Result<bool>.Success(true);
        }

        public async Task<Result<List<UserDto>>> GetAllUsers()
        {
            var users = await _repository.GetAllUsers();
            return Result<List<UserDto>>.Success(users);
        }

        public async Task<Result<UserDto>> GetUserById(int id)
        {
            var user = await _repository.GetUserById(id);
            if (user == null)
                return Result<UserDto>.Fail("هذا المستخدم غير موجود");

            return Result<UserDto>.Success(user);
        }

        public async Task<Result<int>> AddUser(UserDto dto)
        {
            var validation = Validate(dto, isNew: true);
            if (!validation.IsSuccess)
                return Result<int>.Fail(validation.ErrorMessage!);

            // لا تنسخ DTO بدون داعي، ولا تنسى أن تشفر كلمة السر
            dto.Password = HashPassword(dto.Password);

            int newId = await _repository.AddUser(dto);
            if (newId <= 0)
                return Result<int>.Fail("لم تتم الإضافة");

            return Result<int>.Success(newId); // هذا هو الصح، مو dto.UserID
        }

        public async Task<Result<bool>> UpdateUser(int id, UserDto dto)
        {
            var validation = Validate(dto, isNew: false);
            if (!validation.IsSuccess)
                return Result<bool>.Fail(validation.ErrorMessage!);

            var check = await _repository.GetUserById(id);
            if (check == null)
                return Result<bool>.Fail("هذا المستخدم غير موجود");

            // لو المستخدم ما غير كلمة السر، لا ترسلها فاضية
            // في الـ Frontend، لو تركها فاضية، نحتفظ بالقديمة
            if (!string.IsNullOrWhiteSpace(dto.Password))
                dto.Password = HashPassword(dto.Password);
            else
                dto.Password = check.Password; // هنا لازم الـ Repository يرجع الهاش، أو تعدل الـ Procedure

            var result = await _repository.UpdateUser(id, dto);
            if (!result)
                return Result<bool>.Fail("لم تتم عملية التعديل");

            return Result<bool>.Success(true);
        }
        public async Task<Result<bool>> DeleteUser(int id)
        {
            var result=await _repository.GetUserById(id);
            if(result==null)
            return Result<bool>.Fail("هذا المستخدم غير موجود");

            bool deleted=await _repository.DeleteUser(id);
            if(!deleted)
            return Result<bool>.Fail("لم تتم عملية الحذف");

            return Result<bool>.Success(deleted);
        }

   

        public async Task<Result<LoginResponseDto>> Login(LoginDto login)
        {
            if(string.IsNullOrWhiteSpace(login.Username))
            return Result<LoginResponseDto>.Fail("اسم المستخدم مطلوب");

            if(string.IsNullOrEmpty(login.Password))
            return Result<LoginResponseDto>.Fail("الباسورد مطلوب");

            var result=await _repository.GetUserByUsername(login.Username);
            if(result!=null)
            return Result<LoginResponseDto>.Fail("اسم المستخدم او كلمة السر غلط");

            if(!result.IsActive)
            return Result<LoginResponseDto>.Fail("الحساب معطل");

            var hashInput=HashPassword(login.Password);
            if(hashInput!=login.Password)
            return Result<LoginResponseDto>.Fail("الاسم او كلمة السر غلط");

            return Result<LoginResponseDto>.Success(new LoginResponseDto
            {
                UserID=result.UserID,
                Username=result.Username,
                Role=result.Role,
                IsActive=result.IsActive
                
            });
        }

        public async Task<Result<int>> Register(RegisterDto register)
        {
            if(string.IsNullOrWhiteSpace(register.FullName))
            return Result<int>.Fail("الاسم مطلوب");
        
            if(string.IsNullOrWhiteSpace(register.Username))
            return Result<int>.Fail("اسم المستخدم مطلوب");

            if(string.IsNullOrWhiteSpace(register.Phone)||register.Phone.Length!=9||!register.Phone.StartsWith("7"))
            return Result<int>.Fail("رقم الهاتف من 9 ارقام ويبدا برقم 7");

            var result=await _repository.GetUserByUsername(register.Username);
            if(result!=null)
            return Result<int>.Fail("هذا المستخدم موجود من قبل");

            string hashInput=HashPassword(register.Password);

            UserDto user=new UserDto
            {
                UserID=result.UserID,
                Username=result.Username,
                Password=hashInput,
                Role="Cashier",
                Phone=result.Phone,
                IsActive=true
            };

            int newId=await _repository.AddUser(user);
            if(newId<=0)
            return Result<int>.Fail("لم يتم انشاء المستخدم");

            return Result<int>.Success(newId);


        }

    }
}


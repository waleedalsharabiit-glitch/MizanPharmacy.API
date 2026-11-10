namespace MizanPharmacy.API.DTOs
{
    public class RegisterDto
    {
           public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = ""; // للإرسال فقط عند الإضافة والتعديل

         public string Phone { get; set; } = "";

    }
}
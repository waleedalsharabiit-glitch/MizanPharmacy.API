 namespace MizanPharmacy.API.DTOs
{
    public class UserDto
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = ""; // للإرسال فقط عند الإضافة والتعديل
        public string Role { get; set; } = "Cashier";
        public string Phone { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }
}

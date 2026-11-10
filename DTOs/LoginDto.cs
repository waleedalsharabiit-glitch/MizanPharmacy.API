using Microsoft.Extensions.Configuration.UserSecrets;

namespace MizanPharmacy.API.DTOs
{
    public class LoginDto
    {
       public string Username {get;set;}="";
       public string Password{get;set;}="";
    }

    public class LoginResponseDto
    {
        public int UserID{get;set;}
        public string Username{get;set;}="";
        public string Role{get;set;}="";
        public bool IsActive{get;set;}=true;
    }

}

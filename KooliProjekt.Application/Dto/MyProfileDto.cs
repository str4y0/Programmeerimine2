using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Dto
{
    // Sisseloginud kasutaja enda profiil. NB! PasswordHash'i ei tagastata kunagi.
    public class MyProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public bool IsAdmin { get; set; }
    }
}

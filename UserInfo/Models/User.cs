using System;

namespace UserInfo.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int Age { get; set; }
        public DateOnly DOB { get; set; }
        public string Password { get; set; } = null!;
    }
}

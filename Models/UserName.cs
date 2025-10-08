namespace WebLogin.Models
{
    public class UserModel
    {
        internal readonly object _logger;

        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public int Status { get; set; }

        public string CreatedBy { get; set; } = string.Empty;

        public string DateCreated { get; set; } = string.Empty;
            
        public string Role { get; set; } = string.Empty;

        public string LastLogin { get; set; } = string.Empty;

        public byte[] ProfilePic { get; set; }  = Array.Empty<byte>();


        // Extra property for login only
        public string UsernameOrEmail { get; set; } = string.Empty;

    }
}

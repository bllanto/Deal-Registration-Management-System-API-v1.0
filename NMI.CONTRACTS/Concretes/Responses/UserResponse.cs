namespace NMI.CONTRACTS.Concretes.Responses
{
    public class UserResponse
    {
        public string? Username { get; set; }
        public byte[]? PasswordHash { get; set; }
        public byte[]? PasswordSalt { get; set; }
    }
}

namespace eCommerce.Core.Dto
{
    public record RegisterRequest(string? Email, string? Password, string? UserName, GenderOptions Gender);
    
}

namespace Task1Backend.Dtos
{
    public sealed record RegisterRequest(string FirstName, string LastName, string Email);
    public sealed record RequestCodeRequest(string Email);
    public sealed record LoginRequest(string Email, string Code);
    public sealed record LoginResponse(Guid Id, string FirstName, string LastName);
}
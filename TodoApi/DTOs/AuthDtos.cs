namespace TodoApi.DTOs
{
    // Request DTOs
    public record RegisterRequest(string Email, string Password);
    public record LoginRequest(string Email, string Password);
    public record PasskeyLoginRequest(string Email);

    // Response DTOs
    public record AuthResponse(string Token);

}

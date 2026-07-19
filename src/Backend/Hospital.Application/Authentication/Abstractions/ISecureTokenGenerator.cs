namespace Hospital.Application.Authentication.Abstractions;

public interface ISecureTokenGenerator
{
    string CreateToken(int bytes = 64);

    string HashToken(string token);
}

namespace ExamSystem.Application.Ports.Out;

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}
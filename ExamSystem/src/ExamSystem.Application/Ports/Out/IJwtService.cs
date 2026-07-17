using DomainUser = ExamSystem.Domain.Entities.User;

namespace ExamSystem.Application.Ports.Out;

public interface IJwtService
{
    string GenerateToken(DomainUser user, List<string> roles);
}
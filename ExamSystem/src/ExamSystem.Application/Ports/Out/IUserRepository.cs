using DomainUser = ExamSystem.Domain.Entities.User;

namespace ExamSystem.Application.Ports.Out;

public interface IUserRepository
{
    Task<DomainUser?> GetByEmailAsync(string email);
    Task<DomainUser?> GetByIdAsync(int userId);
    Task<DomainUser> CreateAsync(DomainUser user);
    Task UpdateAsync(DomainUser user);
}
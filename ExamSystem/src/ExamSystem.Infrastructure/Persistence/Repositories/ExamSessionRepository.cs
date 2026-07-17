using ExamSystem.Application.Ports.Out;
using ExamSystem.Domain.Entities;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Infrastructure.Persistence.Repositories;

public class ExamSessionRepository : IExamSessionRepository
{
    private readonly AppDbContext _context;

    public ExamSessionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ExamSession> CreateAsync(ExamSession session)
    {
        _context.ExamSessions.Add(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task<ExamSession?> GetByIdAsync(int sessionId)
    {
        return await _context.ExamSessions
            .Include(s => s.Answers)
            .Include(s => s.Result)
            .Include(s => s.User)
            .Include(s => s.ProctorEvents)
            .FirstOrDefaultAsync(s => s.SessionId == sessionId);
    }

    public async Task UpdateAsync(ExamSession session)
    {
        _context.ExamSessions.Update(session);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ExamSession>> GetByExamIdAsync(int examId)
    {
        return await _context.ExamSessions
            .Include(s => s.User)
            .Include(s => s.Result)
            .Include(s => s.ProctorEvents)
            .Where(s => s.ExamId == examId)
            .ToListAsync();
    }
}
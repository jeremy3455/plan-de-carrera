using ExamSystem.Application.Ports.Out;
using ExamSystem.Domain.Entities;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Infrastructure.Persistence.Repositories;

public class ExamRepository : IExamRepository
{
    private readonly AppDbContext _context;

    public ExamRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Exam>> GetActiveExamsAsync()
    {
        return await _context.Exams
            .Include(e => e.Topic)
            .Where(e => e.IsActive)
            .ToListAsync();
    }

    public async Task<Exam?> GetByIdWithQuestionsAsync(int examId)
    {
        return await _context.Exams
            .Include(e => e.Questions.Where(q => q.IsActive))
                .ThenInclude(q => q.AnswerOptions)
            .Include(e => e.Topic)
            .FirstOrDefaultAsync(e => e.ExamId == examId && e.IsActive);
    }

    public async Task<Exam> CreateAsync(Exam exam)
    {
        _context.Exams.Add(exam);
        await _context.SaveChangesAsync();
        return exam;
    }

    public async Task UpdateAsync(Exam exam)
    {
        exam.UpdatedAt = DateTime.UtcNow;
        _context.Exams.Update(exam);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteQuestionAsync(int questionId)
    {
        var question = await _context.Questions.FindAsync(questionId);
        if (question != null)
        {
            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();
        }
    }
}
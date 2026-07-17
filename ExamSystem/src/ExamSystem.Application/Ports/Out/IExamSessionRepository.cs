using System;
using System.Collections.Generic;
using System.Text;
using ExamSystem.Domain.Entities;

namespace ExamSystem.Application.Ports.Out;

public interface IExamSessionRepository
{
    Task<ExamSession> CreateAsync(ExamSession session);
    Task<ExamSession?> GetByIdAsync(int sessionId);
    Task UpdateAsync(ExamSession session);
    Task<List<ExamSession>> GetByExamIdAsync(int examId);
}
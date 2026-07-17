using System;
using System.Collections.Generic;
using System.Text;
using ExamSystem.Domain.Entities;

namespace ExamSystem.Application.Ports.Out;

public interface IExamRepository
{
    Task<List<Exam>> GetActiveExamsAsync();
    Task<Exam?> GetByIdWithQuestionsAsync(int examId);
    Task<Exam> CreateAsync(Exam exam);
    Task UpdateAsync(Exam exam);
    Task DeleteQuestionAsync(int questionId);
}
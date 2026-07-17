using System.Collections.Generic;
using ExamSystem.Application.DTOs;

namespace ExamSystem.Application.Ports.In;

public interface IAdminUseCase
{
    Task<ExamDto> CreateExamAsync(CreateExamDto dto, int userId);
    Task<QuestionDto> AddQuestionAsync(CreateQuestionDto dto);
    Task<List<ExamSessionSummaryDto>> GetMonitoringAsync(int examId);
    Task DeleteQuestionAsync(int questionId);
}

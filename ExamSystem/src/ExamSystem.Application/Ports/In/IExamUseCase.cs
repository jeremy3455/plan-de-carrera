using System;
using System.Collections.Generic;
using System.Text;
using ExamSystem.Application.DTOs;

namespace ExamSystem.Application.Ports.In;

public interface IExamUseCase
{
    Task<List<ExamDto>> GetActiveExamsAsync();
    Task<ExamDetailDto> GetExamByIdAsync(int examId);
    Task<ExamResultDto> SubmitExamAsync(SubmitExamDto submitDto);
}

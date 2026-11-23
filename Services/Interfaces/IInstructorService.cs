using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;
using ElearningMvc.Models.ViewModels;

namespace ElearningMvc.Services.Interfaces;

public interface IInstructorService
{
    Task<IReadOnlyList<Instructor>> GetAllInstructorsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Instructor>> GetHomePageInstructorsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<InstructorListItem>> GetInstructorListAsync(CancellationToken ct = default);
    Task<Instructor?> GetInstructorByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateInstructorAsync(InstructorInputModel model, CancellationToken ct = default);
    Task<OperationResult> UpdateInstructorAsync(InstructorInputModel model, CancellationToken ct = default);
    Task<OperationResult> DeleteInstructorAsync(int id, CancellationToken ct = default);
}

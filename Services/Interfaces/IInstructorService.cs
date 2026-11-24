using ElearningMvc.Common;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface IInstructorService
{
    Task<IReadOnlyList<Instructor>> GetAllInstructorsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Instructor>> GetHomePageInstructorsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<InstructorListItemVM>> GetInstructorListAsync(CancellationToken ct = default);
    Task<Instructor?> GetInstructorByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult> CreateInstructorAsync(InstructorVM model, CancellationToken ct = default);
    Task<OperationResult> UpdateInstructorAsync(InstructorVM model, CancellationToken ct = default);
    Task<OperationResult> DeleteInstructorAsync(int id, CancellationToken ct = default);
}

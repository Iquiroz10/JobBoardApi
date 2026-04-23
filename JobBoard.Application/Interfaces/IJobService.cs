
using JobBoard.Application.DTOs.Jobs;

namespace JobBoard.Application.Interfaces;

public interface IJobService
{
    Task<IEnumerable<JobResponse>> GetAllAsync();
    Task<JobResponse?> GetByIdAsync(int id);
    Task<JobResponse> CreateAsync(CreateJobRequest createJobRequest, int employerId);   
    Task<bool> DeleteAsync(int id);
}
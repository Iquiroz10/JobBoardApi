namespace JobBoard.Application.Interfaces;
using JobBoard.Application.DTOs.JobApplications;
public interface IJobApplicationService
{
    Task<JobApplicationResponse> ApplyAsync(CreateJobApplicationRequest createJobApplicationRequest, int candidateId);
    Task<IEnumerable<JobApplicationResponse>> GetMyApplicationsAsync(int candidateId);
    Task<IEnumerable<JobApplicationResponse>> GetByJobIdAsync(int jobId);
    
}
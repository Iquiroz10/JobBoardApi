using JobBoard.Application.DTOs.JobApplications;
using JobBoard.Application.Interfaces;
using JobBoard.Domain.Entities;
using JobBoard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace JobBoard.Infrastructure.Services;

public class JobApplicationService : IJobApplicationService
{
    private readonly AppDbContext _context;

    public JobApplicationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JobApplicationResponse> ApplyAsync(CreateJobApplicationRequest createJobApplicationRequest, int candidateId)
    {
        var job = new JobApplication
        {
            JobId = createJobApplicationRequest.JobId,
            CandidateId = candidateId,
            CoverLetter = createJobApplicationRequest.CoverLetter,
            
        };

        _context.JobApplications.Add(job);
        await _context.SaveChangesAsync();

        

        return new JobApplicationResponse
        {
            Id = job.Id,
            JobId = job.JobId,            
            CoverLetter = job.CoverLetter,
            Status = job.Status,
            AppliedAt = job.AppliedAt
        };
        
    }

    public async Task<IEnumerable<JobApplicationResponse>> GetByJobIdAsync(int jobId)
    {
      return await _context.JobApplications
        .Include(j => j.Candidate)
        .Where(j => j.JobId == jobId)
        .Select(j => new JobApplicationResponse
        {
            Id = j.Id,
            JobId = j.JobId,        
            Status = j.Status,
            CandidateName = j.Candidate!.FullName,
            AppliedAt = j.AppliedAt,
            CoverLetter = j.CoverLetter
        })
        .ToListAsync();
        
    }

          

    public async Task<IEnumerable<JobApplicationResponse>> GetMyApplicationsAsync(int candidateId)
    {
       return await _context.JobApplications
        .Where(j => j.CandidateId == candidateId)
        .Include(j => j.Candidate)
        .Select(j => new JobApplicationResponse
        {
            Id = j.Id,
            JobId = j.JobId,
            CandidateName = j.Candidate!.FullName,
            Status = j.Status,
            AppliedAt = j.AppliedAt,
            CoverLetter = j.CoverLetter
        }).ToListAsync();
      
    }

}
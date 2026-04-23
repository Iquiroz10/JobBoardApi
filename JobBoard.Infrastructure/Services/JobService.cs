
using JobBoard.Application.Interfaces;
using JobBoard.Infrastructure.Persistence;
using JobBoard.Application.DTOs.Jobs;
using Microsoft.EntityFrameworkCore;
using JobBoard.Domain.Entities;


namespace JobBoard.Infrastructure.Services;
public class JobService : IJobService
{
    private readonly AppDbContext _context;
    

    public JobService(AppDbContext context)
    {
        _context = context;
        
    }

    public  async Task<JobResponse> CreateAsync(CreateJobRequest createJobRequest, int employerId)
    {
        var job = new Job
        {
            Title = createJobRequest.Title,
            Description = createJobRequest.Description,
            Company = createJobRequest.Company,
            Location = createJobRequest.Location,
            Salary = createJobRequest.Salary,
            EmployerId = employerId,         
            IsActive = true
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        var employer = await _context.Users.FindAsync(employerId);

        return new JobResponse
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Company = job.Company,
            Location = job.Location,
            Salary = job.Salary,
            EmployerName = employer!.FullName,
            PostedAt = job.CreatedAt,
            IsActive = job.IsActive
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null) return false;

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<JobResponse>> GetAllAsync()
    {
        return await _context.Jobs
        .Include(j => j.Employer)
        .Where(j => j.IsActive)
        .Select(j => new JobResponse
        {
            Id = j.Id,
            Title = j.Title,
            Description = j.Description,
            Company = j.Company,
            Location = j.Location,
            Salary = j.Salary,
            EmployerName = j.Employer!.FullName,
            PostedAt = j.CreatedAt,
            IsActive = j.IsActive,
           
        } ).ToListAsync();
    }

    public async Task<JobResponse?> GetByIdAsync(int id)
    {
        var job = await _context.Jobs
        .Include(j => j.Employer)
        .FirstOrDefaultAsync(j => j.Id == id && j.IsActive);

        if (job == null) return null;

        return new JobResponse
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Company = job.Company,
            Location = job.Location,
            Salary = job.Salary,
            EmployerName = job.Employer!.FullName,
            PostedAt = job.CreatedAt,
            IsActive = job.IsActive,
        };
    }
}
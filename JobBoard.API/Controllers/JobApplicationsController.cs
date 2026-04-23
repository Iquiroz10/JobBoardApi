using System.Security.Claims;
using JobBoard.Application.DTOs.JobApplications;
using JobBoard.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace JobBoard.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _jobApplicationService;

    public JobApplicationsController(IJobApplicationService jobApplicationService)
    {
        _jobApplicationService = jobApplicationService;
    }

    [HttpPost]
    [Authorize(Roles = "Candidate")]
    public async Task<IActionResult> Apply([FromBody] CreateJobApplicationRequest request)
    {        
        var candidateId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _jobApplicationService.ApplyAsync(request, candidateId);
        return CreatedAtAction(nameof(GetMyApplications), new { id = result.Id }, result);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Candidate")]
    public async Task<IActionResult> GetMyApplications()
    {
        var candidateId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var applications = await _jobApplicationService.GetMyApplicationsAsync(candidateId);
        return Ok(applications);
    }

    [HttpGet("job/{jobId}")]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> GetByJobId(int jobId)
    {
        var applications = await _jobApplicationService.GetByJobIdAsync(jobId);
        return Ok(applications);
    }
    
}
using System.Security.Claims;
using JobBoard.Application.DTOs.Jobs;
using JobBoard.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace JobBoard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var jobs = await _jobService.GetAllAsync();
        return Ok(jobs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var job = await _jobService.GetByIdAsync(id);
        if (job == null) return NotFound();
        return Ok(job);
    }

    [Authorize(Roles = "Employer")]
    [HttpPost]
    
    public async Task<IActionResult> Create([FromBody] CreateJobRequest request)
    {
        var employerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var job = await _jobService.CreateAsync(request, employerId);
        
        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }

    [Authorize(Roles = "Employer")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _jobService.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }

  
}
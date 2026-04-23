using JobBoard.Domain.Enums;
namespace JobBoard.Application.DTOs.JobApplications;
public class JobApplicationResponse
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string? CandidateName { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAt { get; set; }
    public string? CoverLetter { get; set; }
}
namespace JobBoard.Application.DTOs.JobApplications;

public class CreateJobApplicationRequest
{
    public required int JobId { get; set; }
    public string? CoverLetter { get; set; }
}
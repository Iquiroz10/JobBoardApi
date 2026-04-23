
using JobBoard.Domain.Enums;
namespace JobBoard.Domain.Entities;

public class JobApplication
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public Job? Job { get; set; }
    public int CandidateId { get; set; }
    public User? Candidate { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    public string? CoverLetter { get; set; }
}
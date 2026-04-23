
namespace JobBoard.Domain.Entities;

public class Job
{
    public int Id { get; set; }

    public int EmployerId { get; set; }
   
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Company { get; set; }
    public required string Location { get; set; }
    public decimal? Salary { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
     public User? Employer { get; set; }
    public bool IsActive { get; set; }
}
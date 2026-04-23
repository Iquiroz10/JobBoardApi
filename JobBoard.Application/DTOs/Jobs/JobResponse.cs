namespace JobBoard.Application.DTOs.Jobs;
public class JobResponse
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Company { get; set; }
    public required string Location { get; set; }
    public decimal? Salary { get; set; }   

    public DateTime PostedAt { get; set; }
    public bool IsActive { get; set; }

    public required string EmployerName { get; set; }

}
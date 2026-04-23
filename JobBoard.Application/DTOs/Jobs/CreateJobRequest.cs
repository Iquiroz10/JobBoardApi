namespace JobBoard.Application.DTOs.Jobs;
public class CreateJobRequest
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Company { get; set; }
    public required string Location { get; set; }
    public decimal? Salary { get; set; }   
}
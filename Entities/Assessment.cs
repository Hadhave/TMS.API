namespace Tms.Api.Entities;

public class Assessment
{
    // Primary Key
    public int Id { get; set; }

    public required string Title { get; set; }

    public decimal MaxScore { get; set; }

    // Example: 0.30 = 30%
    public decimal Weight { get; set; }

    // Foreign Key
    public int CourseId { get; set; }

    // Navigation Property
    public Course Course { get; set; } = null!;
}
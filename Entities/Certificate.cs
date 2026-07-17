namespace Tms.Api.Entities;

public class Certificate
{
    // Primary Key
    public int Id { get; set; }

    // Natural Key
    public required string SerialNumber { get; set; }

    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;


    // Foreign Keys
    public int StudentId { get; set; }

    public int CourseId { get; set; }


    // Navigation Properties
    public Student Student { get; set; } = null!;

    public Course Course { get; set; } = null!;
}
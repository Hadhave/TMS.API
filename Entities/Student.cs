namespace Tms.Api.Entities;

public class Student
{
    // Primary Key
    public int Id { get; set; }

    // Natural Key
    public required string RegistrationNumber { get; set; }

    public required string Name { get; set; }

    public decimal GPA { get; set; }

    public bool IsActive { get; set; } = true;


    // soft delete
    public bool IsDeleted { get; set; }


    
    public uint Version { get; set; }

    // Navigation Property
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
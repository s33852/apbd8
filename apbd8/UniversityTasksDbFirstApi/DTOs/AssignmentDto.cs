namespace UniversityTasksDbFirstApi.DTOs;

public class AssignmentDto
{
    public int AssignmentId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
    public int MaxPoints { get; set; }
    public bool IsPublished { get; set; }
    public bool IsOverdue { get; set; }
    public int SubmissionCount { get; set; }
}

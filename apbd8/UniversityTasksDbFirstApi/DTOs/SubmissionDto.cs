namespace UniversityTasksDbFirstApi.DTOs;

public class SubmissionDto
{
    public int SubmissionId { get; set; }
    public string StudentFullName { get; set; } = null!;
    public string StudentIndexNumber { get; set; } = null!;
    public string AssignmentTitle { get; set; } = null!;
    public string CourseCode { get; set; } = null!;
    public string RepositoryUrl { get; set; } = null!;
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = null!;
    public int? Score { get; set; }
    public int MaxPoints { get; set; }
    public string? Feedback { get; set; }
}

public class CreateSubmissionDto
{
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public string RepositoryUrl { get; set; } = null!;
}

public class GradeSubmissionDto
{
    public int Score { get; set; }
    public string? Feedback { get; set; }
}

namespace UniversityTasksDbFirstApi.DTOs;

public class StudentDashboardDto
{
    public int StudentId { get; set; }
    public string IndexNumber { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public bool IsActive { get; set; }
    public bool HasAcademicEmail { get; set; }
    public List<EnrollmentSummaryDto> Enrollments { get; set; } = new();
    public List<SubmissionSummaryDto> Submissions { get; set; } = new();
}

public class EnrollmentSummaryDto
{
    public int EnrollmentId { get; set; }
    public string CourseCode { get; set; } = null!;
    public string CourseName { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateOnly EnrolledAt { get; set; }
}

public class SubmissionSummaryDto
{
    public int SubmissionId { get; set; }
    public string AssignmentTitle { get; set; } = null!;
    public string CourseCode { get; set; } = null!;
    public string RepositoryUrl { get; set; } = null!;
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = null!;
    public int? Score { get; set; }
    public int MaxPoints { get; set; }
}

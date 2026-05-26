using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Services;

public class SubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<(SubmissionDto? dto, string? error, int statusCode)> CreateAsync(CreateSubmissionDto request)
    {
        if (string.IsNullOrWhiteSpace(request.RepositoryUrl) || !request.RepositoryUrl.StartsWith("https://"))
            return (null, "RepositoryUrl must be non-empty and start with https://.", 400);

        var student = await _context.Students.FindAsync(request.StudentId);
        if (student is null)
            return (null, $"Student {request.StudentId} not found.", 404);
        if (!student.IsActive)
            return (null, "Student is not active.", 400);

        var assignment = await _context.Assignments
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.AssignmentId == request.AssignmentId);
        if (assignment is null)
            return (null, $"Assignment {request.AssignmentId} not found.", 404);
        if (!assignment.IsPublished)
            return (null, "Assignment is not published.", 400);

        var enrolled = await _context.Enrollments.AnyAsync(e =>
            e.StudentId == request.StudentId &&
            e.CourseId == assignment.CourseId &&
            (e.Status == "Active" || e.Status == "Completed"));
        if (!enrolled)
            return (null, "Student is not enrolled in the course that owns this assignment.", 400);

        var alreadySubmitted = await _context.Submissions.AnyAsync(s =>
            s.AssignmentId == request.AssignmentId && s.StudentId == request.StudentId);
        if (alreadySubmitted)
            return (null, "Student has already submitted this assignment.", 409);

        var now = DateTime.UtcNow;
        var submission = new Submission
        {
            AssignmentId = request.AssignmentId,
            StudentId = request.StudentId,
            RepositoryUrl = request.RepositoryUrl,
            SubmittedAt = now,
            Status = assignment.IsOverdue(now) ? "Late" : "Submitted"
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync();

        var dto = new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            StudentFullName = student.FullName,
            StudentIndexNumber = student.IndexNumber,
            AssignmentTitle = assignment.Title,
            CourseCode = assignment.Course.Code,
            RepositoryUrl = submission.RepositoryUrl,
            SubmittedAt = submission.SubmittedAt,
            Status = submission.Status,
            Score = submission.Score,
            MaxPoints = assignment.MaxPoints,
            Feedback = submission.Feedback
        };

        return (dto, null, 201);
    }

    public async Task<(bool success, string? error, int statusCode)> GradeAsync(int submissionId, GradeSubmissionDto request)
    {
        // Load entity so Change Tracker can detect the update
        var submission = await _context.Submissions
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

        if (submission is null)
            return (false, $"Submission {submissionId} not found.", 404);
        if (request.Score < 0)
            return (false, "Score cannot be negative.", 400);
        if (request.Score > submission.Assignment.MaxPoints)
            return (false, $"Score cannot exceed MaxPoints ({submission.Assignment.MaxPoints}).", 400);

        // Change Tracker detects property changes and generates a targeted UPDATE
        submission.Score = request.Score;
        submission.Feedback = request.Feedback;
        submission.Status = "Graded";

        await _context.SaveChangesAsync();
        return (true, null, 200);
    }

    public async Task<(bool success, string? error, int statusCode)> DeleteAsync(int submissionId)
    {
        var submission = await _context.Submissions.FindAsync(submissionId);
        if (submission is null)
            return (false, $"Submission {submissionId} not found.", 404);
        if (submission.Status == "Graded")
            return (false, "A graded submission cannot be deleted.", 400);

        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();
        return (true, null, 204);
    }
}

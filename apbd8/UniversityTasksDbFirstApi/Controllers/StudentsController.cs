using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public StudentsController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    // GET /api/students/{idStudent}/dashboard
    [HttpGet("{idStudent}/dashboard")]
    public async Task<ActionResult<StudentDashboardDto>> GetDashboard(int idStudent)
    {
        // Single query with projection — no N+1, no AsNoTracking needed (projection bypasses tracking)
        var dashboard = await _context.Students
            .Where(s => s.StudentId == idStudent)
            .Select(s => new StudentDashboardDto
            {
                StudentId = s.StudentId,
                IndexNumber = s.IndexNumber,
                FullName = s.FirstName + " " + s.LastName,
                IsActive = s.IsActive,
                HasAcademicEmail = s.Email.ToLower().EndsWith("@students.example.edu"),
                Enrollments = s.Enrollments.Select(e => new EnrollmentSummaryDto
                {
                    EnrollmentId = e.EnrollmentId,
                    CourseCode = e.Course.Code,
                    CourseName = e.Course.Name,
                    Status = e.Status,
                    EnrolledAt = e.EnrolledAt
                }).ToList(),
                Submissions = s.Submissions.Select(sub => new SubmissionSummaryDto
                {
                    SubmissionId = sub.SubmissionId,
                    AssignmentTitle = sub.Assignment.Title,
                    CourseCode = sub.Assignment.Course.Code,
                    RepositoryUrl = sub.RepositoryUrl,
                    SubmittedAt = sub.SubmittedAt,
                    Status = sub.Status,
                    Score = sub.Score,
                    MaxPoints = sub.Assignment.MaxPoints
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (dashboard is null)
            return NotFound($"Student {idStudent} not found.");

        return Ok(dashboard);
    }
}

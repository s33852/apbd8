using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Services;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionService _service;

    public SubmissionsController(SubmissionService service)
    {
        _service = service;
    }

    // POST /api/submissions
    [HttpPost]
    public async Task<ActionResult<SubmissionDto>> Create([FromBody] CreateSubmissionDto dto)
    {
        var (result, error, statusCode) = await _service.CreateAsync(dto);

        return statusCode switch
        {
            201 => Created(string.Empty, result),
            409 => Conflict(error),
            404 => NotFound(error),
            _   => BadRequest(error)
        };
    }

    // PUT /api/submissions/{idSubmission}/grade
    [HttpPut("{idSubmission}/grade")]
    public async Task<IActionResult> Grade(int idSubmission, [FromBody] GradeSubmissionDto dto)
    {
        var (success, error, statusCode) = await _service.GradeAsync(idSubmission, dto);

        return statusCode switch
        {
            200  => Ok(),
            404  => NotFound(error),
            _    => BadRequest(error)
        };
    }

    // DELETE /api/submissions/{idSubmission}
    [HttpDelete("{idSubmission}")]
    public async Task<IActionResult> Delete(int idSubmission)
    {
        var (success, error, statusCode) = await _service.DeleteAsync(idSubmission);

        return statusCode switch
        {
            204  => NoContent(),
            404  => NotFound(error),
            _    => BadRequest(error)
        };
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TCMS.ServiceAbstraction;
using TCMS.Shared.DTOs.Students;

namespace TCMS.Presentation.API.Controllers;
[ApiController, Route("api/[Controller]")]
[Produces("application/json")]
public class StudentsController(IStudentService service) 
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<StudentDto>>> Get(CancellationToken cancellationToken = default)
        => Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<StudentDetailsDto?>> Get(Guid id, CancellationToken cancellationToken = default)
    {
        var student = await service.GetByIdAsync(id, cancellationToken);

        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(StudentDto),StatusCodes.Status201Created)]
    public async Task<ActionResult<StudentDto?>> Create(StudentCreateDto studentCreateDto, CancellationToken cancellationToken = default)
    {
        var student = await service.CreateAsync(studentCreateDto, cancellationToken);

        if (student is null) return BadRequest("Student Was Not Created!");

        return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> Update(Guid id, StudentUpdateDto studentUpdateDto, CancellationToken cancellationToken = default)
    {
        var result = await service.UpdateAsync(id, studentUpdateDto, cancellationToken);

        return result == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await service.DeleteAsync(id, cancellationToken);

        return result == 0 ? NotFound() : NoContent();
    }
}

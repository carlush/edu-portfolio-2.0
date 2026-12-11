using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using practice.Extensions;
using practice.Requests.Test;
using practice.Responses.Test;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController(ITestRepository testRepository, IMapper mapper) : ControllerBase
{
    [HttpGet("manage")]
    [Authorize(Roles = "Manager")]
    [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTestsForManager([FromQuery] bool? isPublic, [FromQuery] List<int> groupIds, [FromQuery] List<int> studentIds)
    {
        var userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var tests = await testRepository.GetAllAsync(isPublic, groupIds, studentIds);

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    /// <summary>
    /// Получить список тестов (для студента)
    /// </summary>
    [HttpGet("available")]
    [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status200OK)]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetTestsForStudent()
    {
        var studentId = HttpContext.TryGetUserId();

        var tests = await testRepository.GetAllForStudent(studentId);

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTestById(int id)
    {
        var test = await testRepository.GetByIdAsync(id);
        return Ok(mapper.Map<TestResponse>(test));
    }

    /// <summary>
    /// Получить тест по id (для студента)
    /// </summary>
    [HttpGet("available/{id:int}")]
    [ProducesResponseType(typeof(TestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetTestForStudentById(int id)
    {
        var studentId = HttpContext.TryGetUserId();

        var test = await testRepository.GetByIdForStudent(id, studentId);

        return Ok(mapper.Map<TestResponse>(test));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTest([FromBody] CreateTestRequest request)
    {
        var testDto = mapper.Map<TestDto>(request);
        var testId = await testRepository.CreateAsync(testDto);
        return StatusCode(StatusCodes.Status201Created, new { Id = testId });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateTest([FromBody] UpdateTestRequest request)
    {
        await testRepository.UpdateAsync(mapper.Map<TestDto>(request));
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTest(int id)
    {
        await testRepository.DeleteAsync(id);
        return NoContent();
    }
}
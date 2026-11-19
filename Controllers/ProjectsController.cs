using Microsoft.AspNetCore.Mvc;
using projectmanagementapi.Services;

namespace projectmanagementapi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProjectsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get(ProjectService projectService)
    {
        List<Project> p = projectService.GetAll();
        return Ok(p);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(ProjectService projectService, int id)
    {
        Project? p = projectService.GetById(id);

        if (p == null)
        {
            return NotFound();
        }
        return Ok();
    }

}
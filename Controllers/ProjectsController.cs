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
        return Ok(p);
    }

    [HttpPost]
    public IActionResult Post([FromServices]ProjectService projectService, Project project)
    {
        projectService.Add(project);
        return Created();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(ProjectService projectService, int ID)
    {
        projectService.Remove(ID);
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Put(ProjectService projectService, int ID, Project project)
    {
        projectService.Replace(ID, project);
        return Ok();
    }
}
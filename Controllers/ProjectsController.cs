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
        int ret = projectService.Add(project);
        if(ret == -2)
            return BadRequest();
        else if (ret == -1)
            return Conflict();
            
        return CreatedAtAction(nameof(GetById), new {id = project.ID}, project);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(ProjectService projectService, int ID)
    {
        int ret = projectService.Remove(ID);
        if(ret == -1)
            return NotFound();

        return NoContent();
    }

    [HttpPut("{id}")]
    public IActionResult Put(ProjectService projectService, int ID, Project project)
    {
        if(ID != project.ID)
            return BadRequest();

        int ret = projectService.Replace(ID, project);
        if(ret == -1)
            return NotFound();
        else if(ret == -2)
            return BadRequest();

        return NoContent();
    }
}
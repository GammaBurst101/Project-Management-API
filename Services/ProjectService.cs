
using System.Collections.Concurrent;

namespace projectmanagementapi.Services;
public class ProjectService
{
    private ConcurrentDictionary<int, Project> _projects = new ConcurrentDictionary<int, Project>();
    private List<String> validStatus = ["Active", "InActive"];
    public List<Project> GetAll()
    {
        List<Project> allProjects = _projects.Values.ToList();
        return allProjects;
    }

    public Project? GetById(int id)
    {
        Project searchedProject = _projects.ContainsKey(id) ? _projects[id] : null;
        return searchedProject;
    }

    public int Add(Project project)
    {
        if(_projects.ContainsKey(project.ID))
            return -1;
            
        if(!IsValidStatus(project.Status))
            return -2;

        _projects[project.ID] = project;
        return project.ID;
    }

    public int Remove(int id)
    {
        if(!_projects.ContainsKey(id))
            return -1;

        _projects.TryRemove(id, out _);
        return 0;
    }

    public int Replace(int ID, Project project)
    {
        if(!_projects.ContainsKey(ID))
            return -1;

        if(!IsValidStatus(project.Status))
            return -2;
            
        _projects[ID] = project;
        return 0;
    }

    private bool IsValidStatus(string status)
    {
        return validStatus.Contains(status);
    }
}
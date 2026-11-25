
using System.Collections.Concurrent;

namespace projectmanagementapi.Services;
public class ProjectService
{
    private ConcurrentDictionary<int, Project> _projects = new ConcurrentDictionary<int, Project>();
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

    public void Add(Project project)
    {
        _projects[project.ID] = project;
        Console.WriteLine(_projects.Count);

    }

    public void Remove(int id)
    {
        _projects.TryRemove(id, out _);
    }

    public void Replace(int ID, Project project)
    {
        _projects[ID] = project;
    }
}
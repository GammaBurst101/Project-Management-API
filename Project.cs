using System.ComponentModel.DataAnnotations;

namespace projectmanagementapi;

public class Project
{
    [Range(1, int.MaxValue)]
    public int ID {get; set;}

    [Required]
    [StringLength(10)]
    public string Name {get; set;}

    [StringLength(100)]
    public string? Description {get; set;}

    [Required]
    public string Status {get; set;}
}

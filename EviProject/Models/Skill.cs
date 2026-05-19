using System.ComponentModel.DataAnnotations;

namespace EviProject.Models
{
    public class Skill
    {
        public int SkillId { get; set; }
        [Required,StringLength(50),Display(Name ="Skill Name")]
        public string? SkillName { get; set; }
        public virtual ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
    }
}


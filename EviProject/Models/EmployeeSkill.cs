using System.ComponentModel.DataAnnotations.Schema;

namespace EviProject.Models
{
    public class EmployeeSkill
    {
        public int EmployeeSkillId { get; set; }
        [ForeignKey("Skill")]
        public int SkillId { get; set; }
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Skill? Skill { get; set; }
        public virtual Employee? Employee { get; set; }
    }
}

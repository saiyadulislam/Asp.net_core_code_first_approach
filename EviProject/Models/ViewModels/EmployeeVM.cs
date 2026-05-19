using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EviProject.Models.ViewModels
{
    public class EmployeeVM
    {
        public int EmployeeId { get; set; }
        [Required, StringLength(50), Display(Name = "Employee Name")]
        public string EmployeeName { get; set; } = default!;
        public int Salary { get; set; }
        [Required, Display(Name = "Date Of Birth"), Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; } = default!;
        public string? Image { get; set; } = default!;
        [Display(Name = "Image")]
        public IFormFile? ImageFile { get; set; }
        public bool Fresher { get; set; }
        public List<int> SkillList { get; set; }=new List<int>();
    }
}

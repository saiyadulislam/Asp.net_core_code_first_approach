using EviProject.Data;
using EviProject.Models;
using EviProject.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EviProject.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _he;
        public EmployeesController(ApplicationDbContext _context, IWebHostEnvironment _he)
        {
            this._context = _context;
            this._he = _he;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Employee.Include(x=>x.EmployeeSkills).ThenInclude(y=>y.Skill).ToListAsync());
        }
        public IActionResult AddNewSkill(int? id)
        {
            ViewBag.skills = new SelectList(_context.Skills, "SkillId", "SkillName", id.ToString() ?? "");
            return PartialView("_addNewSkill");
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Aggregation()
        {
            var emp = _context.Employee.ToList();
            var db = _context.Employee;
            ViewBag.count = db.Count();
            ViewBag.max = db.Max(e => e.Salary);
            ViewBag.min = db.Min(e => e.Salary);
            ViewBag.sum = db.Sum(e => e.Salary);
            ViewBag.avg = db.Average(e => e.Salary);
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeVM employeeVM, int[] skillId)
        {
            if (ModelState.IsValid)
            {
                Employee employee = new Employee()
                {
                    EmployeeName = employeeVM.EmployeeName,
                    Salary = employeeVM.Salary,
                    DateOfBirth = employeeVM.DateOfBirth,
                    Phone = employeeVM.Phone,
                    Fresher = employeeVM.Fresher
                };

                //For Image
                var file = employeeVM.ImageFile;
                string webroot = _he.WebRootPath;
                string folder = "Images";
                string ext = Path.GetExtension(employeeVM.ImageFile.FileName);
                string imgFileName = Path.GetRandomFileName() + ext;
                string fileSave = Path.Combine(webroot, folder, imgFileName);

                if (file != null)
                {
                    using (var stream = new FileStream(fileSave, FileMode.Create))
                    {
                        employeeVM.ImageFile.CopyToAsync(stream);
                        employee.Image = "/" + folder + "/" + imgFileName;
                    }
                }

                //For Skill
                foreach (var item in skillId)
                {
                    EmployeeSkill employeeSkills = new EmployeeSkill()
                    {
                        Employee = employee,
                        EmployeeId = employee.EmployeeId,
                        SkillId = item
                    };
                    _context.EmployeeSkills.Add(employeeSkills);
                }
                await _context.SaveChangesAsync();
                return PartialView("_success");
            }
            return PartialView("_error");
        }
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int? id)
        {
            var employee = await _context.Employee.FirstOrDefaultAsync(x => x.EmployeeId == id);
            EmployeeVM employeeVM = new EmployeeVM()
            {
                EmployeeId=employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                Salary = employee.Salary,
                DateOfBirth = employee.DateOfBirth,
                Phone = employee.Phone,
                Image = employee.Image,
                Fresher = employee.Fresher
            };
            //skill
            var existingSkill = _context.EmployeeSkills.Where(x => x.EmployeeId == id).ToList();
            foreach (var item in existingSkill)
            {
                employeeVM.SkillList.Add(item.SkillId);
            }
            return View(employeeVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeVM employeeVM, int[] skillId)
        {
            if (ModelState.IsValid)
            {
                Employee employee = new Employee()
                {
                    EmployeeId= employeeVM.EmployeeId,
                    EmployeeName = employeeVM.EmployeeName,
                    Salary = employeeVM.Salary,
                    DateOfBirth= employeeVM.DateOfBirth,
                    Phone= employeeVM.Phone,
                    Fresher= employeeVM.Fresher
                };

                //Image
                var file = employeeVM.ImageFile;
                var oldPic = employeeVM.Image;
                if (file != null)
                {
                    string webroot = _he.WebRootPath;
                    string folder = "Images";
                    string ext = Path.GetExtension(employeeVM.ImageFile.FileName);
                    string imgFileName = Path.GetRandomFileName() + ext;
                    string fileSave = Path.Combine(webroot, folder, imgFileName);

                    using (var stream=new FileStream(fileSave, FileMode.Create))
                    {
                        employeeVM.ImageFile.CopyTo(stream);
                        employee.Image= "/" + folder + "/" + imgFileName;
                    }
                }
                else
                {
                    employee.Image = oldPic;
                }

                //skill
                var existSkill = _context.EmployeeSkills.Where(x => x.EmployeeId == employee.EmployeeId).ToList();
                foreach (var item in existSkill)
                {
                    _context.EmployeeSkills.Remove(item);
                }

                //add new Skill
                foreach (var item in skillId)
                {
                    EmployeeSkill employeeSkills = new EmployeeSkill()
                    {
                        EmployeeId = employee.EmployeeId,
                        SkillId = item
                    };
                    _context.EmployeeSkills.Add(employeeSkills);
                }
                _context.Update(employee);
                await _context.SaveChangesAsync();
                return PartialView("_success");
            }
            return PartialView("_error");
        }

        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int? id)
        {
            var emp= await _context.Employee.FirstOrDefaultAsync(x => x.EmployeeId == id);
            var exitSkill = _context.EmployeeSkills.Where(x => x.EmployeeId == id).ToList();
            foreach(var item in exitSkill)
            {
                _context.EmployeeSkills.Remove(item);
            }
            _context.Remove(emp);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

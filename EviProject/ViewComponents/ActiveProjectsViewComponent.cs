using EviProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace EviProject.ViewComponents
{
    public class ActiveProjectsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public ActiveProjectsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var activeCount = await _context.Employee.CountAsync(p => p.Fresher);

            return View(activeCount);
        }
    }
}
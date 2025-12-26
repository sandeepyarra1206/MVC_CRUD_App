using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentApp116.Models;
using System.Diagnostics;

namespace StudentApp116.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentDbContext studentDB;
        public HomeController(StudentDbContext context)
        {
            studentDB = context;
        }
        public async Task<IActionResult> Index()
        {

            var students = await studentDB.StudentsData.ToListAsync();
            return View(students);
        }
        public IActionResult Create()
        {
            ViewBag.Genders = new List<SelectListItem> {

                     new SelectListItem { Value = "Male", Text = "Male" },
                     new SelectListItem { Value = "Female", Text = "Female" },
                     new SelectListItem { Value = "Other", Text = "Other" },

            };   
              
                    return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(StudentApp stud)
        {
            if (ModelState.IsValid)
            {
                await studentDB.StudentsData.AddAsync(stud);
                await studentDB.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            return View(stud);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || studentDB.StudentsData == null)
            {
                return NotFound();
            }
            var studentdata = await studentDB.StudentsData.FirstOrDefaultAsync(x => x.Id == id);
            if (studentdata == null)
            {
                return NotFound();
            }
            return View(studentdata);
        }
        public async Task<IActionResult> Edit(int? id)

        {
            ViewBag.EditGenders = new List<SelectListItem> {

                     new SelectListItem { Value = "Male", Text = "Male" },
                     new SelectListItem { Value = "Female", Text = "Female" },
                     new SelectListItem { Value = "Other", Text = "Other" },

            };

            if (id == null || studentDB.StudentsData == null)
            {
                return NotFound();
            }
            var studentdata = await studentDB.StudentsData.FindAsync(id);
            if (studentdata == null)
            {
                return NotFound();
            }

            return View(studentdata);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, StudentApp std)
        {
            if (id != std.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                studentDB.StudentsData.Update(std);
                await studentDB.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(std);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || studentDB.StudentsData == null)
            {
                return NotFound();
            }

            var studentdata = await studentDB.StudentsData.FirstOrDefaultAsync(x => x.Id == id);
            if (studentdata == null)
            {
                return NotFound();
            }

            return View(studentdata);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var studentdata = await studentDB.StudentsData.FindAsync(id);
            if (studentdata != null)
            {
                studentDB.StudentsData.Remove(studentdata);
                await studentDB.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Privacy()
        {
            return NotFound();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

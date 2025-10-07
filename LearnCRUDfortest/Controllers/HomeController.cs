using System.Diagnostics;
using LearnCRUDfortest.Migrations;
using LearnCRUDfortest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Internal;

namespace LearnCRUDfortest.Controllers
{
    public class HomeController : Controller
    {


        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        private readonly EmpDbContext _dbContext;


        public HomeController(EmpDbContext context)
        {
            _dbContext = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var data = await _dbContext.TechEmp.ToListAsync();
            return View(data);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(Employee Emp)
        {
            if (ModelState.IsValid)
            {
                await _dbContext.TechEmp.AddAsync(Emp);

            }
            await _dbContext.SaveChangesAsync();
            TempData["Employee_Inserted"] = "Employee Added Successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var emp = await _dbContext.TechEmp.FindAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }

        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null || _dbContext.Product == null)
        //    {
        //        return NotFound();
        //    }
        //    var pd = await _dbContext.Product.FindAsync(id);
        //    if (pd == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(pd);
        [HttpPost]
        [ActionName("Edit")]
        public async Task<IActionResult> EditEmployee(int? id, Employee techEmp)
        {
            if (id == null)
            {
                return NotFound();
            }
            var emp = await _dbContext.TechEmp.FindAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            if(ModelState.IsValid)
            {
                _dbContext.TechEmp.Update(emp);
              
            }
            await _dbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //[HttpPost]
        //public async Task<IActionResult> Edit(int? id, Product pd)
        //{
        //    if (id == null || id != pd.Id || _dbContext.Product == null)
        //    {
        //        return NotFound();
        //    }
        //    var pds = _dbContext.Product.Update(pd);
        //    await _dbContext.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var empD = await _dbContext.TechEmp.FindAsync(id);
            if (empD == null)
            {
                return NotFound();
            }
            return View(empD);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var empDd = await _dbContext.TechEmp.FindAsync(id);
            if (empDd == null)
            {
                return NotFound();
            }
            return View(empDd);  

        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteComfirmed(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var emptech = await _dbContext.TechEmp.FindAsync(id);
            if(emptech == null)
            {
                return NotFound();
            }
            _dbContext.TechEmp.Remove(emptech);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }

    
        
    
}

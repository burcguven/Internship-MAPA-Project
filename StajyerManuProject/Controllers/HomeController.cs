using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StajyerManuProject.Models;
using StajyerManuProject.Services;
using System.Collections.Generic;
using System.IO;

namespace StajyerManuProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly MenuService _menuService;
        private readonly MenuGenerator _menuGenerator;

        private string Password = "abc"; //replace with your actual password
        private readonly string nextMonthMenuFilePath = Path.Combine(Directory.GetCurrentDirectory(), "GeneratedMenus", "menu5.xlsx");

        public HomeController(MenuService menuService, MenuGenerator menuGenerator) //constructor
        {
            _menuService = menuService;
            _menuGenerator = menuGenerator;
        }

        public IActionResult Index() // Index sayfası ne yapıyor
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "menu2.xlsx");
            var menu = _menuService.GetMenuFromExcel(filePath);
            return View(menu);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string password)
        {
            if (password == Password) 
            {
                HttpContext.Session.SetString("IsAuthenticated", "true");
                return RedirectToAction("Edit");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid password, please try again!";
                return View();
            }
        }

        public IActionResult Edit()
        {
            if (HttpContext.Session.GetString("IsAuthenticated") != "true")
            {
                return RedirectToAction("Login");
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "menu2.xlsx");
            var menu = _menuService.GetMenuFromExcel(filePath);
            return View(menu);
        }

        [HttpPost]
        public IActionResult Edit(List<Menu> menus)
        {
            if (HttpContext.Session.GetString("IsAuthenticated") != "true")
            {
                return RedirectToAction("Login");
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "menu2.xlsx");
            _menuService.SaveMenuToExcel(filePath, menus);
            return RedirectToAction("Index");
        }

        public IActionResult NextMonth()
        {
            // Check if the next month's menu file exists, if not, generate and save a new one
            if (!System.IO.File.Exists(nextMonthMenuFilePath))
            {
                GenerateAndSaveNextMonthMenu();
            }

            var menu = _menuService.GetMenuFromExcel(nextMonthMenuFilePath);
            return View(menu);

        }

        private void GenerateAndSaveNextMonthMenu()
        {
            var filePaths = new List<string>
            {
                Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "menu2.xlsx"),
                Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "menu4.xlsx")
            };

            var pastMenus = _menuService.GetMenusFromMultipleFiles(filePaths);
            var allMeals = _menuService.GetAllDishesInList(pastMenus);
            var newMenu = _menuGenerator.GenerateNewMenu(ref pastMenus, ref allMeals);

            // Save the new menu to the specified file
            _menuService.SaveMenuToExcel(nextMonthMenuFilePath, newMenu);
        }

        public IActionResult NextMonthLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult NextMonthLogin(string password)
        {
            if(password == Password){
                HttpContext.Session.SetString("IsAuthenticated", "true");
                return RedirectToAction("NextMonth");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid password, please try again!";
                return View();
            }
        }

        public IActionResult NextMonthEdit()
        {
            if (HttpContext.Session.GetString("IsAuthenticated") != "true")
            {
                return RedirectToAction("NextMonthLogin");
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "GeneratedMenus", "menu5.xlsx");
            var menu = _menuService.GetMenuFromExcel(filePath);
            return View(menu);
        }

        [HttpPost]
        public IActionResult NextMonthEdit(List<Menu> menus)
        {
            if (HttpContext.Session.GetString("IsAuthenticated") != "true")
            {
                return RedirectToAction("NextMonthLogin");
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "GeneratedMenus", "menu5.xlsx");
            _menuService.SaveMenuToExcel(filePath, menus);
            return RedirectToAction("NextMonth");
        }

        public IActionResult ShuffleNextMonthMenu()
        {
            // Generate and save a new menu for the next month
            GenerateAndSaveNextMonthMenu();
            return RedirectToAction("NextMonth");
        }
    }
    
    
}

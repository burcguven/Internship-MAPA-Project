using Microsoft.AspNetCore.Mvc;
using StajyerManuProject.Services;
using System;
using System.Collections.Generic;
using System.IO;

namespace StajyerManuProject.Controllers
{
    public class MenuController : Controller
    {
        private readonly MenuService _menuService;
        private readonly MenuGenerator _menuGenerator;

        public MenuController(MenuService menuService, MenuGenerator menuGenerator)
        {
            _menuService = menuService;
            _menuGenerator = menuGenerator;
        }

        //public IActionResult GenerateNextMonthMenu()
        //{
        //    // Paths to the past menu Excel files
        //    var filePaths = new List<string>
        //    {
        //        Path.Combine(Directory.GetCurrentDirectory(), "menu2.xlsx"),
        //        Path.Combine(Directory.GetCurrentDirectory(), "menu4.xlsx")
        //    };

        //    // Load past menus
        //    var pastMenus = _menuService.GetMenusFromMultipleFiles(filePaths);

        //    // Generate new menu
        //    var newMenu = _menuGenerator.GenerateNewMenu(pastMenus);

        //    // Ensure the directory exists
        //    var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "GeneratedMenus");
        //    if (!Directory.Exists(directoryPath))
        //    {
        //        Directory.CreateDirectory(directoryPath);
        //    }

        //    // Save new menu to a new Excel file
        //    var newFilePath = Path.Combine(directoryPath, "menu5.xlsx");
        //    _menuService.SaveMenuToExcel(newFilePath, newMenu);

        //    // Log or display the file path
        //    return Ok($"New menu saved to {newFilePath}");
        //}
    }
}

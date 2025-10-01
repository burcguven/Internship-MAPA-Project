using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using OfficeOpenXml;
using StajyerManuProject.Models;

namespace StajyerManuProject.Services
{
    public class MenuService
    {
        public List<Menu> GetMenuFromExcel(string filePath)
        {
            var menus = new List<Menu>();

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];

                for (int i = 1; 7 * i + 1 <= 37; i++) // 37 is the format
                {
                    int row = 7 * i - 5;
                    for (int column = 1; column <= worksheet.Dimension.Columns; column++)
                    {
                        var dayValue = worksheet.Cells[row, column].Text;
                        if (DateTime.TryParseExact(dayValue, "M/d/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime day))
                        {
                            menus.Add(new Menu
                            {
                                Day = day,
                                Soup = worksheet.Cells[row + 1, column].Text,
                                MainDish = worksheet.Cells[row + 2, column].Text,
                                SideDish = worksheet.Cells[row + 3, column].Text,
                                Dessert = worksheet.Cells[row + 4, column].Text,
                                Energy = worksheet.Cells[row + 6, column].Text
                            });

                        }
                    }
                }
            }

            return menus;
        }

        public List<Menu> GetMenusFromMultipleFiles(List<string> filePaths)
        {
            var allMenus = new List<Menu>();

            foreach (var filePath in filePaths)
            {
                var menus = GetMenuFromExcel(filePath);
                allMenus.AddRange(menus);
            }

            return allMenus;
        }

        public List<List<string>> GetAllDishesInList(List<Menu> allMenus)
        {
            List<List<string>> matrix = new List<List<string>>(); //List of 4 lists of string
            for (int i = 0; i < 4; i++)                           // idx0 = soup     idx1 = main dish     idx2 = side dish     idx3 = dessert  
            {
                matrix.Add(new List<string>());
            }
            for (int j = 0; j < allMenus.Count(); j++)
            {
                var menu = allMenus[j];
                matrix[0].Add(menu.Soup);
                matrix[1].Add(menu.MainDish);
                matrix[2].Add(menu.SideDish);
                matrix[3].Add(menu.Dessert);
            }
            return matrix;
        }

        public void SaveMenuToExcel(string filePath, List<Menu> menus)
        {
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0]; // Assuming the data is in the first worksheet

                int menuIndex = 0;
                
                for (int i = 1; 7 * i + 1 <= 37; i++) //37 is the limit of the excel for this format
                {
                    int row = 7 * i - 5;
                    for (int column = 1; column <= 5; column++)
                    {
                        if (menuIndex < menus.Count)
                        {
                            var menu = menus[menuIndex++];
                            worksheet.Cells[row, column].Value = menu.Day.ToString("M/d/yyyy");
                            worksheet.Cells[row + 1, column].Value = menu.Soup;
                            worksheet.Cells[row + 2, column].Value = menu.MainDish;
                            worksheet.Cells[row + 3, column].Value = menu.SideDish;
                            worksheet.Cells[row + 4, column].Value = menu.Dessert;
                            worksheet.Cells[row + 6, column].Value = menu.Energy;
                        }
                    }
                }

                package.Save();
            }
        }

        
    }
}

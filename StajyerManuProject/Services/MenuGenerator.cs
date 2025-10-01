using System;
using System.Collections.Generic;
using OfficeOpenXml;
using StajyerManuProject.Models;

namespace StajyerManuProject.Services
{
    public class MenuGenerator
    {
        public bool CheckForFrequency( Dictionary<string,int> dict, int randNum,  List<string> allmeals,  List<string> servedList)
        {
            string dish = allmeals[randNum];
            if (dish == string.Empty) { return false; }
            if (dict.ContainsKey(dish))
            {
                if (dict[dish] > 2)
                {
                    return false;
                }
                int i = 1; int size = servedList.Count;
                while (i<= 5 && size-i >= 0) 
                {
                    if(servedList[size - i] == dish) {
                        return false;
                    }
                    i++;
                }
                return true;
            }
            else
            {
                dict.Add(dish, 0);
                return true;
            }
        }

        public string GetTheMeal( Dictionary<string,int> dict,  List<string> allmeals,  List<string> servedList) 
        {
            string meal;
            int listsize = allmeals.Count;
            var random = new Random();
            int randNum = random.Next(listsize);
            bool check = CheckForFrequency( dict, randNum, allmeals,  servedList);
            while (!check)
            {
                randNum = random.Next(listsize);
                check = CheckForFrequency( dict, randNum,  allmeals, servedList);
            }
            meal = allmeals[randNum];
            allmeals.Remove(meal);
            servedList.Add(meal);
            dict[meal]++;
            return meal;
        }
        public List<Menu> GenerateNewMenu(ref List<Menu> pastMenus, ref List<List<string>> allMeals)
        {
            var random = new Random();
            var newMenus = new List<Menu>();
            

            var month = DateTime.Today.AddMonths(1);
            var nextmonth = month.Month;
            int year = DateTime.Today.Year;
            int dayInMonth = DateTime.DaysInMonth(year, nextmonth);
            int daycounter = 1;
            var firstday = new DateTime(month.Year, nextmonth, daycounter);
            int shiftdays = (int)firstday.DayOfWeek - 1;
            
            List<Dictionary<string, int>> dictList = new List<Dictionary<string, int>>(); //1st dict: soup       2nd dict: main dish     3rd dict: side dish     4th dict: dessert
            for (int i = 0; i < 4; i++)                                                  // string: name of meal        int: number of occurences in that month until now
            {
                dictList.Add(new Dictionary<string, int>());
            }
            List<List<string>> servedMeals = new List<List<string>>(); //list f list to keep track of served meals in order not to put them in the same 5 days of span
            for (int k = 0; k < 4; k++)
            {
                servedMeals.Add(new List<string>());
            }

            for (int i = 1; i <= dayInMonth; i++)
            {
                string soup, maindish, sidedish, dessert;
                var day = new DateTime(month.Year, month.Month, i);

                soup = GetTheMeal( dictList[0],  allMeals[0],  servedMeals[0]);
                maindish = GetTheMeal( dictList[1],  allMeals[1],  servedMeals[1]);
                sidedish = GetTheMeal( dictList[2],  allMeals[2],  servedMeals[2]);
                dessert = GetTheMeal( dictList[3], allMeals[3], servedMeals[3]);

                
                var newMenu = new Menu
                {
                    Day = day,
                    Soup = soup,
                    MainDish = maindish,
                    SideDish = sidedish,
                    Dessert = dessert,
                };
                newMenus.Add(newMenu);
                if (day.DayOfWeek.ToString() == "Friday")
                {
                    i += 2;
                }
            }

            // Shift the days to start on Monday
            for (int i = 0; i < shiftdays; i++)
            {
                newMenus.Insert(0, new Menu { Day = newMenus[0].Day.AddDays(-1) });
            }

            return newMenus;
        }

        public void ClearExcelSheet(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets[0];
                ws.Cells.Clear();
                package.Save();
            }
        }
    }
}

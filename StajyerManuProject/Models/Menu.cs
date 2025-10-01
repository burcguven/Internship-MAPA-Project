namespace StajyerManuProject.Models
{
    public class Menu
    {
        public DateTime Day { get; set; }
        //public string Date { get; set; }
        public string Soup { get; set; }
        public string MainDish { get; set; }
        public string SideDish { set; get; }
        public string Dessert { get; set; }
        public string Energy {  get; set; }

        public Menu()
        {
            Soup = string.Empty;
            MainDish = string.Empty;
            SideDish = string.Empty;
            Dessert = string.Empty;
            Energy = string.Empty;
        }
    }
}

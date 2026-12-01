namespace c_entities01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (AppDbContext db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                Console.WriteLine("Database Created Successfully!");
            }
        }
    }
}

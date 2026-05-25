namespace app1linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
           AppDbContext app = new AppDbContext();
            List<User> userss = new List<User>()
            {
                new User {name = "Fadi" , price = 2000},
                new User {name = "Ali",price = 399},
                new User {name = "Omar",price = 400},
                new User {name = "khaled",price = 300},
                new User {name = "Ola",price = 500},

            };

            //app.users.AddRange(userss);
            //app.users.Update
            //    (
            //    new User() { id = 5, name = "feras", price = 600 }
            //    );

            //app.users.Remove(new
            //    User()
            //{ id = 3 }
            //    );

            var result = app.users
                .Where(x=> x.price > 399)
                .ToList();
            foreach(var re in result)
            {
                Console.WriteLine(re.name);
            }
            app.SaveChanges();

        }
    }
}

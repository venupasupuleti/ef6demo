using System;
using System.Linq;

namespace ef6demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EF6 Database-First CRUD Demo\n");

            // CREATE
            CreateUser("Venu", "venu@email.com", "12345");

            //READ
            //GetAllUsers();

            //// UPDATE
            //UpdateUser(1, "Venu Updated", "venu.new@email.com");

            //// DELETE
            //DeleteUser(1);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // CREATE
        static void CreateUser(string name, string email, string password)
        {
            using (var db = new EF_DemoEntities())
            {
                var user = new User
                {
                    Name = name,
                    Email = email,
                    Password = password
                };

                db.Users.Add(user);
                db.SaveChanges();

                Console.WriteLine($"User '{user.Name}' added successfully with ID = {user.Id}");
            }
        }

        // READ
        static void GetAllUsers()
        {
            using (var db = new EF_DemoEntities())
            {
                var users = db.Users.ToList();

                Console.WriteLine("\nUsers in Database:");
                foreach (var u in users)
                {
                    Console.WriteLine($"ID: {u.Id}, Name: {u.Name}, Email: {u.Email}");
                }
            }
        }

        // UPDATE
        static void UpdateUser(int id, string newName, string newEmail)
        {
            using (var db = new EF_DemoEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    user.Name = newName;
                    user.Email = newEmail;
                    db.SaveChanges();

                    Console.WriteLine($"User with ID {id} updated successfully.");
                }
                else
                {
                    Console.WriteLine($"User with ID {id} not found.");
                }
            }
        }

        // DELETE
        static void DeleteUser(int id)
        {
            using (var db = new EF_DemoEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    db.Users.Remove(user);
                    db.SaveChanges();

                    Console.WriteLine($"User with ID {id} deleted successfully.");
                }
                else
                {
                    Console.WriteLine($"User with ID {id} not found.");
                }
            }
        }
    }
}

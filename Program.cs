
class Program
{
    static void Main(string[] args)
    {
        IContactService manager = new ContactManager();

        bool run = true;
        Console.WriteLine("Welcome to File Contact App!");
        Console.ReadLine();
        while (run)
        {
            Console.Clear();
            Console.WriteLine("===============================");
            Console.WriteLine("===     CONTACT APP v2.0    ===");
            Console.WriteLine("===============================");
            Console.WriteLine("===  1. Add Contact         ===");
            Console.WriteLine("===  2. View All Contacts   ===");
            Console.WriteLine("===  3. Search Contact      ===");
            Console.WriteLine("===  4. Edit Contact        ===");
            Console.WriteLine("===  5. Delete Contact      ===");
            Console.WriteLine("===  6. Exit                ===");
            Console.WriteLine("===============================");

            Console.WriteLine("\nChoose an option (1-6): ");
            string choice = Console.ReadLine()!;
            Console.Clear();
            switch (choice)
            {
                case "1":
                    manager.AddContact();
                    break;
                case "2":
                    manager.ViewAllContacts();
                    break;
                case "3":
                    manager.SearchContact();
                    break;
                case "4":
                    manager.EditContact();
                    break;
                case "5":
                    manager.DeleteContact();
                    break;
                case "6":
                    run = false;
                    Console.WriteLine("Thanks for using the App. GoodByee!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose option between 1 to 6. ");
                    break;
            }

            if (run)
            {
                Console.Write("\nPress Enter to return to Main menu.....");
                Console.ReadLine();
            }
        }
    }
}

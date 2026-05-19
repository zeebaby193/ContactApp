
public class ContactManager : IContactService
{
    private List<Contact> contacts;
    public ContactManager()
    {
        contacts = FileHelper.LoadContacts();
    }
    public void AddContact()
    {
        Console.WriteLine("\n======Add New Contact======");
        Contact c = new Contact();
        c.Id = contacts.Count > 0 ? contacts.Max(x => x.Id) + 1 : 1;
        Console.Write("Name: ");
        c.Name = ReadInput();
        Console.Write("Phone: ");
        c.Phone = ReadInput();
        Console.Write("Email: ");
        c.Email = ReadInput();
        Console.Write("Address: ");
        c.Address = ReadInput();
        contacts.Add(c);
        FileHelper.SaveContacts(contacts);
        Console.WriteLine("\n======Contact Added Successfully!======");
    }

    public void ViewAllContacts()
    {
        Console.WriteLine("\n====All Contacts====");
        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts found.");
            return;
        }
        
        var sorted = contacts.OrderBy(c => c.Name).ToList();
        sorted.ForEach(c => PrintContact(c));
    }

    public void SearchContact()
    {
        Console.WriteLine("\n=====Search Contact=====");
        Console.Write("Enter name of the contact to search: ");
        string name = Console.ReadLine() ?? string.Empty;

        var results = contacts.Where(c => c.Name.ToLower().Contains(name.ToLower())).ToList();

        if (results.Count == 0)
        {
            Console.WriteLine("No contact matched your search.");
            return;
        }
        Console.WriteLine($"\n{results.Count} result(s) found:\n");
        results.ForEach(c => PrintContact(c));
    }

    public void EditContact()
    {
        Console.WriteLine("\n====Edit Contact====");
        Console.Write("Enter the Id of the contact to edit: ");

        int Id;
        bool isValid = int.TryParse(Console.ReadLine()!, out Id);
        if (!isValid)
        {
            Console.WriteLine("Invalid Id entered.");
            return;
        }

        Contact? target = contacts.FirstOrDefault(c => c.Id == Id);

        if (target == null)
        {
            Console.WriteLine("Contact not found.");
            return;
        }

        Console.WriteLine($"\nEditing: {target.Name}");
        Console.WriteLine("(Press Enter to keep current value)\n");

        Console.Write($"Name [{target.Name}]: ");
        string newName = Console.ReadLine()!;
        if (newName != "") target.Name = newName;

        Console.Write($"Phone [{target.Phone}]: ");
        string newPhone = Console.ReadLine()!;
        if (newPhone != "") target.Phone = newPhone;

        Console.Write($"Email [{target.Email}]: ");
        string newEmail = Console.ReadLine()!;
        if (newEmail != "") target.Email = newEmail;

        Console.Write($"Address [{target.Address}]: ");
        string newAddress = Console.ReadLine()!;
        if (newAddress != "") target.Address = newAddress;

        FileHelper.SaveContacts(contacts);
        Console.WriteLine("\n=====Contact updated successfully!=====");
    }

    public void DeleteContact()
    {
        Console.WriteLine("\n=====Delete Contact=====");
        Console.Write("Enter the Id of the contact to delete: ");

        int Id;
        bool isValid = int.TryParse(Console.ReadLine()!, out Id);

        if (!isValid)
        {
            Console.WriteLine("Invalid Id entered.");
            return;
        }

        Contact? target = contacts.FirstOrDefault(c => c.Id == Id);

        if (target == null)
        {
            Console.WriteLine("Contact not found.");
            return;
        }
        Console.Write($"Are you sure you want to delete '{target?.Name}'? (yes/no)");
        string confirm = Console.ReadLine()?.ToLower() ?? "no";

        if (confirm == "yes")
        {
            contacts.Remove(target!);
            FileHelper.SaveContacts(contacts);
            Console.WriteLine("\n====Contact deleted successfully!====");
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }
    }

    private void PrintContact(Contact c)
    {
        Console.WriteLine("================");
        Console.WriteLine($"Id      : {c.Id}");
        Console.WriteLine($"Name    : {c.Name}");
        Console.WriteLine($"Phone   : {c.Phone}");
        Console.WriteLine($"Email   : {c.Email}");
        Console.WriteLine($"Address : {c.Address}");
        Console.WriteLine("=================");
    }

    private string ReadInput()
    {
        string? input = null;

        while (string.IsNullOrWhiteSpace(input))
        {
            input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("This path cannot be empty. Please try again.");
                Console.ResetColor();
            }
        }
        return input!;
    }
}
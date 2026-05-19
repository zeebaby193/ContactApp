
public class FileHelper
{
    private static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "contacts.txt");

    public static void SaveContacts(List<Contact> contacts)
    {
        List<string> lines = new List<string>();
        foreach (Contact c in contacts)
        {
            string line = $"{c.Id}|{c.Name}|{c.Phone}|{c.Email}|{c.Address}";
            lines.Add(line);
        }
        File.WriteAllLines(filePath, lines);
        Console.WriteLine("Contacts saved to Desktop successfully!");
    }

    public static List<Contact> LoadContacts()
    {
        List<Contact> contacts = new List<Contact>();

        if (!File.Exists(filePath))
        {
            Console.WriteLine("No existing contact file found. Starting fresh.");
            return contacts;
        }
        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            if (parts.Length == 5)
            {
                Contact c = new Contact()
                {
                    Id = int.Parse(parts[0]),
                    Name = parts[1],
                    Phone = parts[2],
                    Email = parts[3],
                    Address = parts[4]
                };
                contacts.Add(c);
            }
        }

        Console.WriteLine($"{contacts.Count} contact(s) loaded from desktop.");
        return contacts;
    }
}
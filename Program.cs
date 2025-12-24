using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    
    delegate bool Validate(string value);

    static void Main(string[] args)
    {
        StudentContext db = new StudentContext();
        string inputFile = "student_data.txt";
        string invalidFile = "invalid_entries.txt";

       
        Validate validateARID = arid => Regex.IsMatch(arid, @"^\d{4}-arid-\d{4}$");
        Validate validateEmail = email => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

       
        if (File.Exists(inputFile))
        {
            foreach (string line in File.ReadAllLines(inputFile))
            {
                string[] parts = line.Split('|');
                if (parts.Length == 2 && validateARID(parts[0]) && validateEmail(parts[1]))
                {
                    db.StudentDatas.Add(new StudentData { ARID_Number = parts[0], Email = parts[1] });
                }
                else
                {
                    File.AppendAllText(invalidFile, line + Environment.NewLine);
                }
            }
            db.SaveChanges();
            Console.WriteLine("Data Processed and Saved to SQL.");
            Console.WriteLine("Total Records in DB: " + db.StudentDatas.Count());

        }

       
 

      
        var list2021 = db.StudentDatas.Where(s => s.ARID_Number.StartsWith("2021")).ToList();
        Console.WriteLine("2021 Students Count: " + list2021.Count);

   
        var sorted = db.StudentDatas.OrderBy(s => s.ARID_Number).ToList();
        Console.WriteLine("First Student in List: " + sorted.FirstOrDefault()?.ARID_Number);

        
        var counts = db.StudentDatas.GroupBy(s => s.ARID_Number.Substring(0, 4))
                                    .Select(g => new { Year = g.Key, Total = g.Count() });

        foreach (var item in counts)
        {
            Console.WriteLine($"Year {item.Year}: {item.Total} Students");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        
        string name = " ece ";
        name = name.Trim();                

        string file = "INVOICE_01.PDF";
        bool isPdf = file.ToLower().EndsWith(".pdf");

        DateTime exam = new DateTime(2026, 12, 7, 14, 30, 0);
        exam = exam.AddDays(7);              

        Console.WriteLine("[" + name + "] | PDF: " + isPdf + " | Exam: " + exam.ToString("dd.MM.yyyy HH:mm"));
        Console.WriteLine();

       
        string[] rows = {
            "ali yılmaz;85.5;ceng",
            "ECE kaya;92.0;se",
            ";70.0;ceng",
            "ismail demir;78.25;ceng"
        };

        CultureInfo tr = new CultureInfo("tr-TR");
        StringBuilder sb = new StringBuilder();
        double total = 0;
        int count = 0;

        foreach (string row in rows)
        {
            string[] parts = row.Split(';');

            string studentName = parts[0].Trim();
            string scoreText = parts[1].Trim();
            string dept = parts[2].Trim();

            if (string.IsNullOrWhiteSpace(studentName))
            {
                continue;
            }

        
            studentName = tr.TextInfo.ToTitleCase(studentName.ToLower(tr));
            dept = dept.ToUpperInvariant();


            double score;
            bool ok = double.TryParse(scoreText, NumberStyles.Any, CultureInfo.InvariantCulture, out score);
            if (!ok)
            {
                continue;
            }

            sb.AppendLine(studentName + " | " + dept + " | Score: " + score.ToString("F2", CultureInfo.InvariantCulture));
            total = total + score;
            count = count + 1;
        }

        double average = total / count;
        sb.AppendLine("Average: " + average.ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine(sb.ToString());

    
        Console.Write("Course code (e.g. ceng201): ");
        string course = Console.ReadLine().Trim().ToUpperInvariant();

        Console.Write("Exam date (dd.MM.yyyy): ");
        string input = Console.ReadLine().Trim();

        DateTime examDate;
        bool dateOk = DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out examDate);

        if (!dateOk)
        {
            Console.WriteLine("Invalid");
            return;
        }

        TimeSpan left = examDate - DateTime.Today;

        if (left.Days < 0)
        {
            Console.WriteLine(course + ": passed");
        }
        else
        {
            Console.WriteLine(course + ": " + left.Days + " days left (" + left.TotalHours + " hours)");
        }

        if (examDate.DayOfWeek == DayOfWeek.Saturday || examDate.DayOfWeek == DayOfWeek.Sunday)
        {
            Console.WriteLine("Weekend exam!");
        }

        Console.WriteLine("ISO format    : " + examDate.ToString("yyyy-MM-dd"));
        Console.WriteLine("Turkish format: " + examDate.ToString("d MMMM yyyy dddd", tr));
    }
}
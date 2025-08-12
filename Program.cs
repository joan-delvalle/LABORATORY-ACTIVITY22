using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY22
{
    internal class Program
    {
        class Email
        {
            public string Original { get; set; }
            public string Normalized { get; set; }
            public string Name { get; set; }
            public string Domain { get; set; }

            private static Regex emailPattern = new Regex(
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase
            );

            public Email(string email)
            {
                Original = email.Trim();
                Normalized = Original.ToLower();

                if (IsValid())
                {
                    string[] parts = Normalized.Split('@');
                    Name = parts[0];
                    Domain = parts[1];
                }
            }

            public bool IsValid()
            {
                return emailPattern.IsMatch(Normalized);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter comma-separated emails:");
            string input = Console.ReadLine();

            string[] emailStrings = input.Split(',');
            List<Email> validEmails = new List<Email>();
            List<string> invalidEmails = new List<string>();

            foreach (string emailStr in emailStrings)
            {
                Email email = new Email(emailStr);

                if (email.IsValid())
                    validEmails.Add(email);
                else
                    invalidEmails.Add(email.Original);
            }

            var grouped = validEmails
                .GroupBy(e => e.Domain)
                .OrderBy(g => g.Key);

            Console.WriteLine("\n Invalid Emails ");
            if (invalidEmails.Count > 0)
                foreach (var inv in invalidEmails)
                    Console.WriteLine(inv);
            else
                Console.WriteLine("None");

            Console.WriteLine("\n Emails Grouped by Domain ");
            foreach (var group in grouped)
            {
                Console.WriteLine(group.Key + ":");
                foreach (var email in group)
                {
                    Console.WriteLine("  " + email.Normalized);
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}


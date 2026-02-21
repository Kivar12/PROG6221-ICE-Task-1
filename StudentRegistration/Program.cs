using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistrationTool
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var greetingMessage = "Welcome to the Student Registration Tool";
            Console.WriteLine(greetingMessage);


            Console.WriteLine("Please enter your student name: ");
            string? rawName = Console.ReadLine(); 

            string name = (string.IsNullOrWhiteSpace(rawName) ? "Anonymous Student" : rawName);
            name = name.Trim();

            Console.WriteLine("Please enter your preferred programming language: ");
            string? rawLanguage = Console.ReadLine();

            string language = (string.IsNullOrWhiteSpace(rawLanguage) ? "C#" : rawLanguage);
            language = language.Trim();

            string nameUpper = name.ToUpper();

            var registrationMessage = $"Student {nameUpper} prefers {language} programming";

            Console.WriteLine(registrationMessage);
        }
    }
}

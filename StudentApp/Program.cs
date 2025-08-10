
using System;
using System.Collections.Generic;
using System.IO;

namespace StudentApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputFilePath = "students.txt";
            string outputFilePath = "report.txt";

            var processor = new StudentResultProcessor();

            try
            {
                List<Student> students = processor.ReadStudentsFromFile(inputFilePath);
                processor.WriteReportToFile(students, outputFilePath);
                Console.WriteLine("Report generated successfully in report.txt.");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine(" Error: Input file not found.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine(" Invalid Score Format: " + ex.Message);
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine(" Missing Field: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Unexpected Error: " + ex.Message);
            }
        }
    }
}

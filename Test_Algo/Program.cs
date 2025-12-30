using System;
using System.Collections.Generic;
using System.Linq;

namespace Test_Algo
{
   
    class Program
    {
        static DoublyLinkedList studentList = new DoublyLinkedList();
        static int nextStudentId = 1; // لتوليد أرقام طلاب تلقائية

      
        static double GetValidScore(string prompt)
        {
            double score;
            Console.Write(prompt);

           
            while (!double.TryParse(Console.ReadLine(), out score) || score < 0 || score > 100)
            {
                Console.Write("Plese Enter a valid score  between 0 and 100: ");
            }

            return score;
        }

   
      
        static void InputFiveStudents()
        {
            Console.WriteLine("________________________________________");
            Console.WriteLine("        Ener data for 5 studant");
            Console.WriteLine("________________________________________");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"\n Studant #{i + 1}:");
                AddNewStudent();
            }
        }

      
        static void AddNewStudent()
        {
            Student student = new Student();
            student.Id = nextStudentId++;

            Console.Write("Enter full Name: ");
            student.FullName = Console.ReadLine();

            Console.Write("Enter Governorate ");
            student.Governorate = Console.ReadLine();

           
            student.Test1 = GetValidScore("Enter Score Test 1 ");
            student.Test2 = GetValidScore("Enter Scoree Test 2 ");

           
            student.CalculateAverageAndGrade();

           
            Console.WriteLine("\n Where do you want to add the student?");

            Console.WriteLine("1. At the beginning of the list ?");
            Console.WriteLine("2. At the end of the list");

            Console.Write("Choose option (1 or 2): ");

            string choice = Console.ReadLine();
            if (choice == "1")
            {
                studentList.AddFirst(student);
            }
            else
            {
                studentList.AddLast(student);
            }
        }

        ///  القائمة الرئيسية
  
        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("_____________________________");
            Console.WriteLine("  Student Management System ");
            Console.WriteLine("_____________________________");
            Console.WriteLine("1. Enter data for 5 students ");
            Console.WriteLine("2. Add new student");
            Console.WriteLine("3.Display all Students   ");
            Console.WriteLine("4. Sort students by name");
            Console.WriteLine("5.Sort student by average ");
            Console.WriteLine("6.Search students by specific average  ");
            Console.WriteLine("7.Display student with average   > 85");
            Console.WriteLine("8.Delete student by id ");
            Console.WriteLine("9.exist");
            Console.WriteLine("_____________________________");
            Console.Write("Choose option: ");
        }

        ///  بداية البرنامج
        
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

           
            AddSampleData();

            bool exit = false;

            while (!exit)
            {
                ShowMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        InputFiveStudents();
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("_____________________________");
                        Console.WriteLine("     Add new student     ");
                        Console.WriteLine("_____________________________");
                        AddNewStudent();
                        break;
                    case "3":
                        Console.Clear();
                        studentList.DisplayAll();
                        break;
                    case "4":
                        Console.Clear();
                        studentList.SortByName();
                        studentList.DisplayAll();
                        break;
                    case "5":
                        Console.Clear();
                        studentList.SortByAverage();
                        studentList.DisplayAll();
                        break;
                    case "6":
                        Console.Clear();
                        Console.WriteLine("_____________________________");
                        Console.WriteLine("    Search students by average   ");
                        Console.WriteLine("_____________________________");
                        Console.Write("  Enter target average : ");

                        double targetAvg;
                        if (double.TryParse(Console.ReadLine(), out targetAvg))
                        {
                            studentList.SearchByAverage(targetAvg);
                        }
                        else
                        {
                            Console.WriteLine("✗ please enter a valid number ");
                        }
                        break;
                    case "7":
                        Console.Clear();
                        studentList.Above85();
                        break;
                    case "8":
                        Console.Clear();
                        Console.WriteLine("_____________________________");
                        Console.WriteLine("    Delete student by id ");
                        Console.WriteLine("_____________________________");
                        studentList.DisplayAll();
                        Console.Write("\n Enter student id to delete: ");

                        int idToDelete;
                        if (int.TryParse(Console.ReadLine(), out idToDelete))
                        {
                            studentList.DeleteById(idToDelete);
                        }
                        else
                        {
                            Console.WriteLine("✗ plase enter a valid number");
                        }
                        break;
                    case "9":
                        exit = true;
                        Console.WriteLine("\nThank you !");
                        break;
                    default:
                        Console.WriteLine("✗Invalid option, plese try again ");
                        break;
                }

                if (!exit && choice != "9")
                {
                    Console.WriteLine("\nPress any key to return to main menu");
                    Console.ReadKey();
                }
            }
        }

       
      
        static void AddSampleData()
        {
            
            Student[] sampleStudents = new Student[]
            {
                new Student { Id = nextStudentId++, FullName = "Ghadeer", Governorate = "Damas", Test1 = 86, Test2 = 90 },
                new Student { Id = nextStudentId++, FullName = "Aya", Governorate = "Alebo", Test1 = 70, Test2 = 80 },
                new Student { Id = nextStudentId++, FullName = "Ibraheem", Governorate = "Idleab", Test1 = 61, Test2 = 65 },
                new Student { Id = nextStudentId++, FullName = "Lamees", Governorate = "Damas", Test1 = 92, Test2 = 92 },
                new Student { Id = nextStudentId++, FullName = "Sarah", Governorate = "Damas", Test1 = 50, Test2 = 58 }
            };

            foreach (var student in sampleStudents)
            {
                student.CalculateAverageAndGrade();
                studentList.AddLast(student);
            }

            Console.WriteLine("✓Sample data loaded for testing");
        }
    }
}
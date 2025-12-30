using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Algo
{
    public class Student
    {

        public int Id { get; set; }              
        public string FullName { get; set; }     
        public string Governorate { get; set; }   
        public double Test1 { get; set; }        
        public double Test2 { get; set; }         
        public double Average { get; private set; } 
        public Grade FinalGrade { get; private set; } 

        

        public void CalculateAverageAndGrade()
        {
           
            Average = (Test1 + Test2) / 2.0;

            if (Average < 60)
                FinalGrade = Grade.Failed;
            else if (Average < 75)
                FinalGrade = Grade.Good;
            else if (Average < 85)
                FinalGrade = Grade.Very_Good;
            else
                FinalGrade = Grade.Super;
        }
        public void Display()
        {
            Console.WriteLine("______________________________");
            Console.WriteLine($"Namber: {Id}");
            Console.WriteLine($"full Name: {FullName}");
            Console.WriteLine($"Governorate: {Governorate}");
            Console.WriteLine($"Score test 1: {Test1}");
            Console.WriteLine($"Score test 2: {Test2}");
            Console.WriteLine($"Average: {Average:F2}");
            Console.WriteLine($"Grade: {GetGrade()}");
            Console.WriteLine("______________________________");
        }
        public string GetGrade()
        {
            return FinalGrade switch
            {
                Grade.Failed => "fail",
                Grade.Good=> "good",
                Grade.Very_Good => "very good",
                Grade.Super => "Exelant",
                _ => "Undefined"
            };
        }
    }
}

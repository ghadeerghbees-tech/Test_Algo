using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Algo
{
    public class DoublyLinkedList
    {
        private DoublyNode head; // رأس القائمة
        private DoublyNode tail; // ذيل القائمة
        private int count;       // عدد العناصر
      
        
        public DoublyLinkedList()
        {
            head = null;
            tail = null;
            count = 0;
        }
         
       
        public void AddLast(Student student)
        {
            DoublyNode newNode = new DoublyNode(student);

            if (head == null) 
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
            count++;
            Console.WriteLine("Student added Successfully at the end of the list");
        }
        
        public void AddFirst(Student student)
        {
            DoublyNode newNode = new DoublyNode(student);

            if (head == null) 
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Previous = newNode;
                head = newNode;
            }
            count++;
            Console.WriteLine("Student added Successfully at the beginning of the list");
        }
        
        public bool DeleteById(int id)
        {
            if (head == null) // القائمة فارغة
            {
                Console.WriteLine("The list is empty!");
                return false;
            }

            DoublyNode current = head;

            while (current != null)
            {
                if (current.Data.Id == id)
                {
                    // العثور على الطالب
                    if (current == head && current == tail) // العقدة الوحيدة
                    {
                        head = null;
                        tail = null;
                    }
                    else if (current == head) // العقدة الأولى
                    {
                        head = head.Next;
                        head.Previous = null;
                    }
                    else if (current == tail) // العقدة الأخيرة
                    {
                        tail = tail.Previous;
                        tail.Next = null;
                    }
                    else // عقدة في المنتصف
                    {
                        current.Previous.Next = current.Next;
                        current.Next.Previous = current.Previous;
                    }

                    count--;
                    Console.WriteLine($"✓ Student with {id} deleted Successfully");
                    return true;
                }
                current = current.Next;
            }

            Console.WriteLine($"✗ No student found with Id {id}");
            return false;
        }
        /// عرض جميع الطلاب
       
        public void DisplayAll()
        {
            if (head == null)
            {
                Console.WriteLine("No Student in the list !");
                return;
            }

            Console.WriteLine("________________________________________");
            Console.WriteLine("         All Student List");
            Console.WriteLine("________________________________________");

            DoublyNode current = head;
            int studentNumber = 1;

            while (current != null)
            {
                Console.WriteLine($"\nStudent  {studentNumber}:");
                current.Data.Display();
                current = current.Next;
                studentNumber++;
            }

            Console.WriteLine($"\nTotal Students: {count}");
        }
       
        public void SortByName()
        {
            if (head == null || head.Next == null)
                return;

          
            List<Student> students = ToList();

         
            students = students.OrderBy(s => s.FullName).ToList();

           
            RebuildList(students);

            Console.WriteLine("✓ Studentes sorted by name successfully");
        }

       
       
       
        public void SortByAverage()
        {
            if (head == null || head.Next == null)
                return;

           
            List<Student> students = ToList();
    students = students.OrderBy(s => s.Average).ToList();

    
            RebuildList(students);

            Console.WriteLine("✓ Students sorted by average successfully");
        }

       
 
     
        public void SearchByAverage(double targetAverage)
        {
            if (head == null)
            {
                Console.WriteLine("No students in the list!");
                return;
            }

           
            List<Student> students = ToList();

           
            students = students.OrderBy(s => s.Average).ToList();
        List<Student> foundStudents = new List<Student>();

          
            int left = 0;
            int right = students.Count - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (Math.Abs(students[mid].Average - targetAverage) < 0.01) 
                {
                
                    foundStudents.Add(students[mid]);

                
                    int i = mid + 1;
                    while (i < students.Count && Math.Abs(students[i].Average - targetAverage) < 0.01)
                    {
                        foundStudents.Add(students[i]);
                        i++;
                    }

                
                    int j = mid - 1;
                    while (j >= 0 && Math.Abs(students[j].Average - targetAverage) < 0.01)
                    {
                        foundStudents.Add(students[j]);
                        j--;
                    }

                    break;
                }
                else if (students[mid].Average < targetAverage)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

        
            if (foundStudents.Count > 0)
            {
                Console.WriteLine($"________________________________________");
                Console.WriteLine($"  Students With average {targetAverage:F2}");
                Console.WriteLine($"________________________________________");

                foreach (var student in foundStudents)
                {
                    student.Display();
                }
            }
            else
            {
                Console.WriteLine($"✗No students found with average{targetAverage:F2}");
            }
        }

      
        public void Above85()
        {
            if (head == null)
            {
                Console.WriteLine("No students in the list!");
                return;
            }

            List<Student> topStudents = new List<Student>();
            DoublyNode current = head;

            while (current != null)
            {
                if (current.Data.Average > 85)
                {
                    topStudents.Add(current.Data);
                }
                current = current.Next;
            }

            if (topStudents.Count > 0)
            {
                Console.WriteLine("________________________________________");
                Console.WriteLine("     Students with Average > 85");
                Console.WriteLine("________________________________________");

                foreach (var student in topStudents)
                {
                    student.Display();
                }
            }
            else
            {
                Console.WriteLine("✗ No students with averge above 85");
            }
        }

     
    
        private List<Student> ToList()
        {
            List<Student> students = new List<Student>();
            DoublyNode current = head;

            while (current != null)
            {
                students.Add(current.Data);
                current = current.Next;
            }

            return students;
        }

        private void RebuildList(List<Student> students)
        {
          
            head = null;
            tail = null;
            count = 0;

           
            foreach (var student in students)
            {
                AddLast(student);
            }
        }

        public int Count => count;
    }
  }


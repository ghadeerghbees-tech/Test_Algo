using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Algo
{
    class DoublyNode
    {
        public Student Data { get; set; }     
        public DoublyNode Previous { get; set; } 
        public DoublyNode Next { get; set; }     

       
        public DoublyNode(Student student)
        {
            Data = student;
            Previous = null;
            Next = null;
        }
    }
}

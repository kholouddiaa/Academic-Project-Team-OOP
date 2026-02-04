using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inhiretance
{
    internal class Person
    {
       
        public string Name { get; set; }
        public int Age { get; set; }


        public string GetDetails()
        {
            return $"Name: {Name}, Age: {Age}";
        }
    }
}

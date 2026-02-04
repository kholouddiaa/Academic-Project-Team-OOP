using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inhiretance
{
    internal class Student : Person
    { 

public int Gradee { get; set; }
        public string GetDetails()
        {
            return $" Detailes  {base.GetDetails()} Grade {Gradee} ";
        }

    }



}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inhiretance
{
    internal class Teacher : Person
      
    {
        public string Subject { get; set; }
        public string GetDetails()
        {
                        return $" Detailes  {base.GetDetails()} Subject {Subject} ";
        }

    }
}

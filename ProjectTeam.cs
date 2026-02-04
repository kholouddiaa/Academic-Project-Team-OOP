using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Inhiretance
{
    internal class ProjectTeam
    {
        public string Name { get; set; }
       public List<Teacher> Teachers { get; set; }  
         public List<Student> Students { get; set; }

        public ProjectTeam()
        {
            Teachers = new List<Teacher>();
            Students = new List<Student>();
        }
        public void AssignTeacher (Teacher teacher)
        {
          
            
            Teachers.Add(teacher);
        }
        public void AssignStudent (Student student)
        {
           
           
            Students.Add(student);
        }
    public string  GetTeamDetails()
        {
            StringBuilder details = new StringBuilder();
            details.AppendLine($"Project Team: {Name}");
            details.AppendLine("Teachers:");
            foreach (var teacher in Teachers)
            {
                details.AppendLine($"- {teacher.GetDetails()}");
            }
            details.AppendLine("Students:");
            foreach (var student in Students)
            {
                details.AppendLine($"- {student.GetDetails()}");
            }
        
            return details.ToString();
        }
       
    }
}

namespace Inhiretance
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Teacher teacher1 = new Teacher { Name = "Mr. Smith", Age = 40, Subject = "Mathematics" };
            Teacher teacher2 = new Teacher { Name = "Ms. Johnson", Age = 35, Subject = "Science" };

            Student student1 = new Student { Name = "Alice", Age = 20, Gradee = 99 };
            Student student2 = new Student { Name = "Bob", Age = 22, Gradee = 85 };
            ProjectTeam team1 = new ProjectTeam();
             team1.Name = "Team Alpha";
             team1.AssignTeacher(teacher1);
             team1.AssignTeacher(teacher2);
             team1.AssignStudent(student1);
             team1.AssignStudent(student2);

            Console.WriteLine(team1.GetTeamDetails());
        }
    }
}

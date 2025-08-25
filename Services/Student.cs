namespace MediatorPattern.Services
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public static class Students
    {
        public static List<Student> All { get; set; } = new List<Student>();
    }
}

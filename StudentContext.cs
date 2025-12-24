using System.Data.Entity;

public class StudentContext : DbContext
{
    // The name "StudentDB" must match the name in your App.config
    public StudentContext() : base("StudentDB") { }

    public DbSet<StudentData> StudentDatas { get; set; }
}
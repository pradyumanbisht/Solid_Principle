using System;

    public class StudentService
{
    //SPR
    //private StudentRepository repository = new StudentRepository();

    //OCP
    //private StudentRepository repository;
    //public StudentService(StudentRepository repo)
    //{
    //    repository = repo;
    //}

    //LSP
    //private IStudentRepository repository;

    //public StudentService(IStudentRepository repo)
    //{
    //    repository = repo;
    //}

    //DIP
    private IStudentWriter writer;
    private IStudentReader reader;

    public StudentService(IStudentWriter writer, IStudentReader reader)
    {
        this.writer = writer;
        this.reader = reader;
    }

    //SRP, OCP, LSP & ISP
    //public void AddStudent(int id, string name, int age)
    //{
    //    repository.AddStudent(id, name, age);
    //    Console.WriteLine("Student {0} added successfully.",id);
    //}

    //DIP
    public void AddStudent(int id, string name, int age)
    {
        writer.AddStudent(id, name, age);
        Console.WriteLine("Student {0} added successfully.",id);
    }


    //SRP, OCP, LSP & ISP
    //public void DisplayAllStudents()
    //{
    //    int count = repository.GetCount();

    //    if (count == 0)
    //    {
    //        Console.WriteLine("No students found.");
    //        return;
    //    }

    //    for (int i = 0; i < count; i++)
    //    {
    //        Console.WriteLine("ID: {0}, Name: {1}, Age: {2}", repository.GetId(i), repository.GetName(i), repository.GetAge(i));
    //    }
    //}

    //DIP
    public void DisplayAllStudents()
    {
        int count = reader.GetCount();

        if (count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("ID: {0}, Name: {1}, Age: {2}", reader.GetId(i), reader.GetName(i), reader.GetAge(i));
        }
    }
}   
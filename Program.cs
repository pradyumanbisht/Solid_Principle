using System;
    public class Program
    {
        static void Main(string[] args)
        {
        //SPR
        //StudentService service = new StudentService();

        //OCP
        //Console.WriteLine("--- Using In-Memory Storage ---");
        //StudentRepository memoryRepo = new StudentRepository();
        //StudentService service = new StudentService(memoryRepo);

        //service.AddStudent(1, "Mohit", 20);
        //service.AddStudent(2, "Harshit", 19);
        //service.AddStudent(3, "Arunava", 25);

        //Console.WriteLine("\n--- All Students ---");
        //service.DisplayAllStudents();

        //Console.WriteLine("\n--- Using File Storage ---");
        //FileStudentRepository fileRepo = new FileStudentRepository();
        //StudentService service1 = new StudentService(fileRepo);//Throws error as object of FileStudentRepository cannot be used with type of StudentRepository

        //LSP
        IStudentRepository repo = null;
        Console.WriteLine("Choose storage type:- \n1:In-Memory Storage\n2:File Storage");
        int choice = int.Parse(Console.ReadLine());
        switch (choice)
        {
            case 1:
                repo = new StudentRepository();
                break;
            case 2:
                repo = new FileStudentRepository();
                break;
            default:
                Console.WriteLine("Invalid Choice");
                break;
        }

        //LSP & ISP
        //StudentService service = new StudentService(repo);

        //DIP
        StudentService service = new StudentService(repo, repo);

        service.AddStudent(1, "Mohit", 20);
        service.AddStudent(2, "Harshit", 19);
        service.AddStudent(3, "Arunava", 25);

        Console.WriteLine("\n--- All Students ---");
        service.DisplayAllStudents();

    }
}
using System;

    //OCP
    //public class FileStudentRepository

    //LSP
    public class FileStudentRepository : IStudentRepository
    {
        private string filePath = "students.txt";

        public void AddStudent(int id, string name, int age)
        {
            string line = id + "," + name + "," + age;
            File.AppendAllText(filePath, line + Environment.NewLine);
        }
        public int GetCount()
        {
            if (!File.Exists(filePath))
            {
                return 0;
            }
            return File.ReadAllLines(filePath).Length;
        }

        public int GetId(int index)
        {
            string[] parts = File.ReadAllLines(filePath)[index].Split(',');
            return int.Parse(parts[0]);
        }

        public string GetName(int index)
        {
            string[] parts = File.ReadAllLines(filePath)[index].Split(',');
            return parts[1];
        }

        public int GetAge(int index)
        {
            string[] parts = File.ReadAllLines(filePath)[index].Split(',');
            return int.Parse(parts[2]);
        }
    }
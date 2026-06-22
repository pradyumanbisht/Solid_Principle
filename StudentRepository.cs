using System;

    //OCP
    //public class StudentRepository

    //LSP
    public class StudentRepository : IStudentRepository
    {
        private int[] id = new int[100];
        private string[] name = new string[100];
        private int[] age = new int[100];
        private int count = 0;

        public void AddStudent(int id, string name, int age)
        {
            this.id[count] = id;
            this.name[count] = name;
            this.age[count] = age;
            count++;
        }

        public int GetCount()
        {
            return count;
        }

        public int GetId(int index)
        {
            return id[index];
        }

        public string GetName(int index)
        {
            return name[index];
        }

        public int GetAge(int index)
        {
            return age[index];
        }
    }
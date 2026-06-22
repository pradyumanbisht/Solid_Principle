using System;

    public interface IStudentReader
    {
        int GetCount();
        int GetId(int index);
        string GetName(int index);
        int GetAge(int index);
    }

﻿using modul5_103082400027;

class Program
{
    static void Main(string[] args)
    {
        SimpleDataBase<int> db = new SimpleDataBase<int>();

        db.AddNewData(10);
        db.AddNewData(30);
        db.AddNewData(82);

        db.PrintAllData();
    }
}


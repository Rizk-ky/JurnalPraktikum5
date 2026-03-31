using System;
using System.Collections.Generic;

class Penjumlahan
{
    public void JumlahTigaAngka<T>(T a, T b, T c)
    {
        Console.WriteLine("Hasil penjumlahan: " + ((dynamic)a + (dynamic)b + (dynamic)c));
    }
}

class SimpleDataBase<T>
{
    private List<T> storedData = new List<T>();
    private List<DateTime> inputDates = new List<DateTime>();

    public void AddNewData(T data)
    {
        storedData.Add(data);
        inputDates.Add(DateTime.UtcNow);
    }

    public void PrintAllData()
    {
        for (int i = 0; i < storedData.Count; i++)
        {
            Console.WriteLine("Data " + (i + 1) + " berisi: " + storedData[i] +
                              ", yang disimpan pada waktu UTC: " + inputDates[i]);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Penjumlahan penjumlahan = new Penjumlahan();

        double angka1 = 10;
        double angka2 = 30;
        double angka3 = 82;

        penjumlahan.JumlahTigaAngka(angka1, angka2, angka3);

        SimpleDataBase<double> data = new SimpleDataBase<double>();

        data.AddNewData(angka1);
        data.AddNewData(angka2);
        data.AddNewData(angka3);

        data.PrintAllData();
    }
}
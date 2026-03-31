using System;

public class pemrosesData
{
    public void dapatkanNilaiTerbesar<T>(T a, T b, T c)
    {
        dynamic[] nilai = { a, b, c };
        dynamic terbesar = nilai[0];
        for (int i = 1; i < nilai.Length; i++)
        {
            if (nilai[i] > terbesar)
            {
                Console.WriteLine(nilai[i]);
            }
        }
    }
}

class program
{
    static void Main(string[] args)
    {
        pemrosesData data = new pemrosesData();
    }
}
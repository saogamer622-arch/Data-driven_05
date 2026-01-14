using System;

class DataDriven
{
    public int CalculateSum()
    {
        int sum = 0;

        while (true)
        {
            Console.Write("ป้อนตัวเลข (เลขติดลบเพื่อหยุด): ");
            int number = int.Parse(Console.ReadLine());

            if (number < 0)
            {
                break; // หยุด loop เมื่อเป็นเลขติดลบ
            }

            sum += number;
        }

        return sum;
    }
}

class Program
{
    static void Main()
    {
        DataDriven data = new DataDriven();
        int result = data.CalculateSum();

        Console.WriteLine("ผลรวมของตัวเลขทั้งหมด = " + result);
    }
}


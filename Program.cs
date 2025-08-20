using System;

class Program
{
    static void Main(string[] args)
    {
        // Bước 2: Khai báo biến tỉ giá
        double rate = 23000;

        // Bước 3: Nhập số tiền USD từ bàn phím
        Console.Write("Enter USD amount: ");
        double usd = Convert.ToDouble(Console.ReadLine());

        // Bước 4: Tính ra VND
        double vnd = usd * rate;

        // Hiển thị kết quả
        Console.WriteLine(usd + " USD = " + vnd + " VND");
    }
}

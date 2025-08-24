using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ex 01: ");
            Console.Write("1. ");
            Console.WriteLine("Nhap nhiet do C:");
            int c = int.Parse(Console.ReadLine());
            int kelvin = c + 273;
            int fahrenheit = c * 18 / 10 + 32;
            Console.WriteLine("kelvin= " + kelvin);
            Console.WriteLine("fahrenheit= " + fahrenheit);

            Console.Write("2. ");
            Console.WriteLine("Nhap ban kinh hinh cau:");
            double r = double.Parse(Console.ReadLine());
            double pi = 3.14159;
            double dientich = 4 * pi * r * r;
            double thetich = 4.0 / 3.0 * pi * r * r * r;
            Console.WriteLine("Surface: " + dientich);
            Console.WriteLine("Volume: " + thetich);

            Console.Write("3. ");
            Console.WriteLine("Nhap so thu nhat:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap so thu hai:");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine(a + " + " + b + " = " + (a + b));
            Console.WriteLine(a + " - " + b + " = " + (a - b));
            Console.WriteLine(a + " x " + b + " = " + (a * b));
            Console.WriteLine(a + " / " + b + " = " + (a / b));
            Console.WriteLine(a + " mod " + b + " = " + (a % b));

            Console.WriteLine("Ex 02: ");
            Console.Write("1. ");
            Console.WriteLine("Nhap so thu nhat:");
            int A = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap so thu hai:");
            int B = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap phep toan (+,-,*,/,%)");
            char op = char.Parse(Console.ReadLine());
            int ketqua = 0;
            if (op == '+') ketqua = a + b;
            else if (op == '-') ketqua = A - B;
            else if (op == '*') ketqua = A * B;
            else if (op == '/') ketqua = A / B;
            else if (op == '%') ketqua = A % B;
            Console.WriteLine("Ket qua: " + ketqua);

            Console.WriteLine("2. ");
            for (int y = -5; y <= 5; y++)
            {
                int x = y * y + 2 * y + 1;
                Console.WriteLine("y = " + y + " => x = " + x);
            }

            Console.Write("3. ");
            Console.WriteLine("Nhap quang duong (km):");
            double d = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap gio:");
            double h = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap phut:");
            double m = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap giay:");
            double s = double.Parse(Console.ReadLine());
            double timeHours = h + (m / 60) + (s / 3600);
            double speedKmH = d / timeHours;
            double speedMilesH = speedKmH / 1.609;
            Console.WriteLine("Van toc km/h: " + speedKmH);
            Console.WriteLine("Van toc miles/h: " + speedMilesH);

            Console.Write("4. ");
            Console.WriteLine("Nhap ban kinh hinh cau:");
            double R = double.Parse(Console.ReadLine());
            double Pi = 3.14159;
            double DienTich = 4 * Pi * R * R;
            double TheTich = 4.0 / 3.0 * Pi * R * R * R;
            Console.WriteLine("Surface: " + DienTich);
            Console.WriteLine("Volume: " + TheTich);

            Console.Write("5. ");
            Console.WriteLine("Nhap 1 ky tu:");
            char X = char.Parse(Console.ReadLine());

            if ("aeiouAEIOU".IndexOf(X) >= 0)
            {
                Console.WriteLine("Day la nguyen am");
            }
            else if (char.IsDigit(X))
            {
                Console.WriteLine("Day la chu so");
            }
            else
            {
                Console.WriteLine("Day la ky hieu khac");
            }
        }
    }
}

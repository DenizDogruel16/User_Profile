using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User_Profile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ad, soyad, yas, meslek;
            Console.Write("Adiniz: ");
            ad = Console.ReadLine();
            Console.Write("Soyadiniz: ");
            soyad = Console.ReadLine();
            Console.Write("Yas: ");
            yas = Console.ReadLine();
            Console.Write("meslek: ");
            meslek = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine("***** User Profile *****");
           
            Console.WriteLine();
            Console.WriteLine("Ad: " + ad);
            Console.WriteLine("Soyad: " + soyad);
            Console.WriteLine("yas: " + yas);
            Console.WriteLine("Meslek: " + meslek);
            Console.WriteLine();
            Console.WriteLine("***** User Profile *****");
            Console.Read();
        }
    }
}

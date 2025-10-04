using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Bir kahve içsek bize iyi gelecek!");
        Console.WriteLine();
        
        // Kahve isimlerini saklamak için liste oluştur
        List<string> kahveListesi = new List<string>();
        
        // Kullanıcıdan 5 kahve ismi al
        Console.WriteLine("Lütfen 5 kahve ismi girin:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Kahve {i + 1}: ");
            string kahveIsmi = Console.ReadLine();
            kahveListesi.Add(kahveIsmi);
        }
        
        Console.WriteLine();
        Console.WriteLine("Girilen Kahve İsimleri:");
        
        // Foreach döngüsü ile kahve listesini yazdır (renkli çıktı ile)
        int sira = 1;
        foreach (string kahve in kahveListesi)
        {
            // Magenta/pink renk ile "Kahve X:" kısmını yazdır
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write($"Kahve {sira}: ");
            
            // Yeşil renk ile kahve ismini yazdır
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(kahve);
            
            // Rengi varsayılana döndür
            Console.ResetColor();
            sira++;
        }
        
        Console.WriteLine();
        Console.WriteLine("Afiyet olsun! ☕");
        Console.ReadKey();
    }
}

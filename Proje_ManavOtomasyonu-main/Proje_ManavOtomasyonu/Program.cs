namespace Proje_ManavOtomasyonu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] toptanciMeyve = { "Elma", "Armut", "Muz", "Çilek", "Karpuz" };
            string[] toptanciSebze = { "Domates", "Salatalık", "Biber", "Patlıcan", "Havuç" };

            string[] manavMeyve = new string[5];
            double[] manavMeyveKilo = new double[5];
            int manavMeyveSay = 0;

            string[] manavSebze = new string[5];
            double[] manavSebzeKilo = new double[5];
            int manavSebzeSay = 0;

            string[] musteriUrun = new string[5];
            double[] musteriKilo = new double[5];
            int musteriSay = 0;

            Console.WriteLine("HALE HOŞGELDİNİZ");

            while (true)
            {
                Console.WriteLine("Meyve için m, Sebze için s yazın:");
                string secim = Console.ReadLine().ToLower();

                if (secim == "m")
                {
                    Console.WriteLine("Toptancıdaki meyveler:");
                    for (int i = 0; i < toptanciMeyve.Length; i++)
                        Console.WriteLine("- " + toptanciMeyve[i]);

                    Console.Write("Manav hangi meyveyi almak istiyor: ");
                    string urun = Console.ReadLine();

                    bool bulundu = false;
                    for (int i = 0; i < toptanciMeyve.Length; i++)
                        if (toptanciMeyve[i] == urun)
                            bulundu = true;

                    if (bulundu)
                    {
                        Console.Write("Kaç kilo almak istiyorsunuz: ");
                        double kilo = Convert.ToDouble(Console.ReadLine());

                        bool zatenVar = false;
                        for (int i = 0; i < manavMeyveSay; i++)
                        {
                            if (manavMeyve[i] == urun)
                            {
                                manavMeyveKilo[i] += kilo;
                                zatenVar = true;
                                break;
                            }
                        }

                        if (!zatenVar)
                        {
                            manavMeyve[manavMeyveSay] = urun;
                            manavMeyveKilo[manavMeyveSay] = kilo;
                            manavMeyveSay++;
                        }
                    }
                    else
                        Console.WriteLine("Toptancıda böyle bir meyve yok!");
                }
                else if (secim == "s")
                {
                    Console.WriteLine("Toptancıdaki sebzeler:");
                    for (int i = 0; i < toptanciSebze.Length; i++)
                        Console.WriteLine("- " + toptanciSebze[i]);

                    Console.Write("Manav hangi sebzeyi almak istiyor: ");
                    string urun = Console.ReadLine();

                    bool bulundu = false;
                    for (int i = 0; i < toptanciSebze.Length; i++)
                        if (toptanciSebze[i] == urun)
                            bulundu = true;

                    if (bulundu)
                    {
                        Console.Write("Kaç kilo almak istiyorsunuz: ");
                        double kilo = Convert.ToDouble(Console.ReadLine());

                        bool zatenVar = false;
                        for (int i = 0; i < manavSebzeSay; i++)
                        {
                            if (manavSebze[i] == urun)
                            {
                                manavSebzeKilo[i] += kilo;
                                zatenVar = true;
                                break;
                            }
                        }

                        if (!zatenVar)
                        {
                            manavSebze[manavSebzeSay] = urun;
                            manavSebzeKilo[manavSebzeSay] = kilo;
                            manavSebzeSay++;
                        }
                    }
                    else
                        Console.WriteLine("Toptancıda böyle bir sebze yok!");
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim!");
                }

                Console.Write("Başka bir arzunuz var mı? (e/h): ");
                string cevap = Console.ReadLine().ToLower();
                if (cevap == "h")
                    break;
            }

            Console.WriteLine("\n=== MANAVA HOŞGELDİNİZ ===");

            while (true)
            {
                Console.WriteLine("Meyve için m, Sebze için s yazın:");
                string secim = Console.ReadLine().ToLower();

                if (secim == "m")
                {
                    if (manavMeyveSay == 0)
                    {
                        Console.WriteLine("Manavda hiç meyve yok!");
                        continue;
                    }

                    Console.WriteLine("Manavın meyveleri:");
                    for (int i = 0; i < manavMeyveSay; i++)
                        Console.WriteLine(manavMeyve[i] + " - " + manavMeyveKilo[i] + " kg");

                    Console.Write("Müşteri hangi meyveyi almak istiyor: ");
                    string urun = Console.ReadLine();

                    bool satisYapildi = false;
                    for (int i = 0; i < manavMeyveSay; i++)
                    {
                        if (manavMeyve[i] == urun)
                        {
                            Console.Write("Kaç kilo almak istiyor: ");
                            double kilo = Convert.ToDouble(Console.ReadLine());

                            if (kilo <= manavMeyveKilo[i])
                            {
                                manavMeyveKilo[i] -= kilo;

                                bool zatenVar = false;
                                for (int j = 0; j < musteriSay; j++)
                                {
                                    if (musteriUrun[j] == urun)
                                    {
                                        musteriKilo[j] += kilo;
                                        zatenVar = true;
                                        break;
                                    }
                                }

                                if (!zatenVar)
                                {
                                    musteriUrun[musteriSay] = urun;
                                    musteriKilo[musteriSay] = kilo;
                                    musteriSay++;
                                }

                                Console.WriteLine(urun + " müşteriye satıldı.");
                            }
                            else
                            {
                                Console.WriteLine("Manavda yeterli miktar yok!");
                            }

                            satisYapildi = true;
                            break;
                        }
                    }

                    if (!satisYapildi)
                        Console.WriteLine("Manavda böyle bir ürün yok!");
                }
                else if (secim == "s")
                {
                    if (manavSebzeSay == 0)
                    {
                        Console.WriteLine("Manavda hiç sebze yok!");
                        continue;
                    }

                    Console.WriteLine("Manavın sebzeleri:");
                    for (int i = 0; i < manavSebzeSay; i++)
                        Console.WriteLine(manavSebze[i] + " - " + manavSebzeKilo[i] + " kg");

                    Console.Write("Müşteri hangi sebzeyi almak istiyor: ");
                    string urun = Console.ReadLine();

                    bool satisYapildi = false;
                    for (int i = 0; i < manavSebzeSay; i++)
                    {
                        if (manavSebze[i] == urun)
                        {
                            Console.Write("Kaç kilo almak istiyor: ");
                            double kilo = Convert.ToDouble(Console.ReadLine());

                            if (kilo <= manavSebzeKilo[i])
                            {
                                manavSebzeKilo[i] -= kilo;

                                bool zatenVar = false;
                                for (int j = 0; j < musteriSay; j++)
                                {
                                    if (musteriUrun[j] == urun)
                                    {
                                        musteriKilo[j] += kilo;
                                        zatenVar = true;
                                        break;
                                    }
                                }

                                if (!zatenVar)
                                {
                                    musteriUrun[musteriSay] = urun;
                                    musteriKilo[musteriSay] = kilo;
                                    musteriSay++;
                                }

                                Console.WriteLine(urun + " müşteriye satıldı.");
                            }
                            else
                            {
                                Console.WriteLine("Manavda yeterli miktar yok!");
                            }

                            satisYapildi = true;
                            break;
                        }
                    }

                    if (!satisYapildi)
                        Console.WriteLine("Manavda böyle bir ürün yok!");
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim!");
                }

                Console.Write("Başka arzunuz var mı? (e/h): ");
                string cevap2 = Console.ReadLine().ToLower();
                if (cevap2 == "h")
                    break;
            }

            Console.WriteLine("\nMÜŞTERİNİN ALDIKLARI");
            for (int i = 0; i < musteriSay; i++)
                Console.WriteLine(musteriUrun[i] + " - " + musteriKilo[i] + " kg");

        }
    }
}

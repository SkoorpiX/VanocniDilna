using System.Globalization;

namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");


        List<string> darky = new List<string>();
        List<double> cena = new List<double>();
        
        Nacteni(darky, cena);
        VypisPocet(darky, cena);
        VypisPocetPocet(darky);
        
        Console.ReadLine();
    }


    static void Nacteni(List<string> darky, List<double> cena)
    {
        bool beh = true;
        while (beh)
        {
            Console.WriteLine("Jaky darek chces pridat? (Nech prazdny radek pro ukonceni)");
            Console.WriteLine("Zadej jeho nazev: ");
            string nazev = Console.ReadLine();
            

            if (nazev == "")
            {
                beh = false;
                ;
            }
            else
            {
                Console.WriteLine("Zadej jeho cenu: ");
                double cenacena = Convert.ToInt32(Console.ReadLine());
                cena.Add(cenacena);
                darky.Add(nazev);
            }
            
        }
        
    }

    static void VypisPocet(List<string> darky, List<double> cena)
    {

        Console.WriteLine();
        Console.WriteLine("poradi darku: ");
        for (int i = 0; i < darky.Count; i++)
        {
            Console.WriteLine((i+1) + "." + darky[i] + " Cena: " + cena[i]);
            
        }
        Console.WriteLine();

    }

    static void VypisPocetPocet(List<string> darky)
    {
        Console.WriteLine("Vypis pocet");
        Console.WriteLine("Pocet darku: " + darky.Count);
        
    }
    
    

    
    
}

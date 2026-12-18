namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");


        List<string> darky = new List<string>();
        List<double> cena = new List<double>();
    }


    static void Nacteni(List<string> darky, List<double> cena)
    {
        Console.WriteLine("Jaky darek chces pridat");

        while (true)
        {
            Console.WriteLine("Darek");
            string nazev = Console.ReadLine();

            if (nazev == "")
            {
                break;
            }
            
            darky.Add(nazev);
            
        }
        
    }

    static void VypisPocet(List<string> darky, List<double> cena)
    {

        Console.WriteLine();
        Console.WriteLine("poradi darku: ");
        for (int i = 0; i < darky.Count; i++)
        {
            Console.WriteLine((i+1) + "." + darky[i] + "kusu");
        }
        

    }

    static void VypisPocetPocet(List<string> darky)
    {
        Console.WriteLine("Vypis pocet");
        Console.WriteLine("Pocet darku: " + darky.Count);
    }
    
    

    
    
}

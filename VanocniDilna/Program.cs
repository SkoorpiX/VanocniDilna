namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");


        List<string> darky = new List<string>();
        
        
        Nacteni(darky);
        VypisPocet(darky);
        VypisPocetPocet(darky);
        Stromecek();
        Console.ReadLine();
    }


    static void Nacteni(List<string> darky)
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
                
            }
            else
            {
               
                darky.Add(nazev);
            }
            
        }
        
    }

    static void VypisPocet(List<string> darky)
    {

        Console.WriteLine();
        Console.WriteLine("poradi darku: ");
        for (int i = 0; i < darky.Count; i++)
        {
            Console.WriteLine((i+1) + "." + darky[i]);
            
        }
        Console.WriteLine();

    }

    static void VypisPocetPocet(List<string> darky)
    {
        Console.WriteLine("Vypis pocet");
        Console.WriteLine("Pocet darku: " + darky.Count);
        
    }

    static void Stromecek()
    {
        Console.WriteLine("Please enter the number of triangles in your tree: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            for (int j = 0; j < i; j++)
            {
                string branch = new String('*', j);
                Console.WriteLine(branch.PadLeft(n + 3) + "*" + branch);
            }
        }
    }
    
    

    
    
}

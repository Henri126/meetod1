
using System.ComponentModel.Design;

internal class Program
{
    private static void Main(string[] args)
    {
        Random juhuarv = new Random();

        Console.WriteLine("kas sa soovid münti visata, või täringut veeretada?");
        string müntVõiTäring = Console.ReadLine();
        if (müntVõiTäring == "münt")
        {   Console.WriteLine(Münt(juhuarv));     }
        else if (müntVõiTäring == "täring")
        { Console.WriteLine(Täring(juhuarv))   };
            List<string> ostunimekiri = new List<string>();
        Console.WriteLine("sisesta oma tänane poeskäigunimekiri");
        string kasutajasisestus = "";

        GetUserInput(kasutajasisestus, ostunimekiri);

        Console.WriteLine("See on sinu nimikiri; \n");
        foreach (var söök in ostunimekiri)
        {
            Console.WriteLine($" -*- {söök}");
        }

        GetUserInput(kasutajasisestus, ostunimekiri);
    }

    static List<string> GetUserInput(string kasutajasisestus, List<string> ostunimekiri)
    {
        while (kasutajasisestus == "") 
        {
            Console.WriteLine("palun järgmine ost nimekirja, kirjuta \"nüüd on kõik \" et lõpetada:");
            kasutajasisestus = Console.ReadLine();
            if (kasutajasisestus == "rohkem pole")
            {
                break;
            }
            ostunimekiri.Add(kasutajasisestus);
            kasutajasisestus = "";
        }
        return ostunimekiri;
    }
}

//static - staatiline selles klasssis 
//private - meetod on saadavl ainult selles klassis 
//public - meetod on saadaval ainult selles klassis, või teistes klassides mis pärib selle klassi andmed



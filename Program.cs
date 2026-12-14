namespace PairImpairBoucle;

class Program
{
    static void Main(string[] args)
    {
        string reponse;

        do
        {
            // Demander un nombre à l'utilisateur
            Console.Write("Entrez un nombre : ");
            int nombre = Convert.ToInt32(Console.ReadLine());

            // Vérifier si le nombre est pair ou impair
            if (nombre % 2 == 0)
            {
                Console.WriteLine("Le nombre est pair.");
            }
            else
            {
                Console.WriteLine("Le nombre est impair.");
            }

            // Demander si l'utilisateur souhaite recommencer
            Console.Write("Voulez-vous proposer un autre nombre ? (y/n) : ");
            reponse = Console.ReadLine();

        } while (reponse == "y");

        Console.WriteLine("Fin du programme.");
    }
}
```
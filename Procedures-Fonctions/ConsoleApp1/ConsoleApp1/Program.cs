namespace ConsoleApp1
{
    internal class Program
    {

        // Affiche la factorielle de nb
        static void AfficherFactorielle(int nb)
        {
            int i;
            int resultat = 1;
            for (i = 2; i <= nb; i++)
            {
                resultat = resultat * i;
            }
            Console.WriteLine("{0}! = {1}", nb, resultat);
        }

        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Entrez un entier (négatif pour arrêter) : ");
            n = Convert.ToInt32(Console.ReadLine());
            while (n >= 0)
            {
                AfficherFactorielle(n);
                Console.WriteLine("Entrez un entier (négatif pour arrêter) : ");
                n = Convert.ToInt32(Console.ReadLine());
            }

        }

    }

}
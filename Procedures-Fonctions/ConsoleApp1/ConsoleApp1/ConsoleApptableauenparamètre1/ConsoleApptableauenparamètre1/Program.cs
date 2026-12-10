namespace ConsoleApptableauenparamètre1
{
    internal class Program
    {
        // Rend 10 points de vie à chaque membre de l'équipe
        static void SoignerEquipe(int[] pv)
        {
            int i;
            for (i = 0; i < pv.Length; i++)
            {
                pv[i] = pv[i] + 10;
            }
        }

        static void Main(string[] args)
        {
            int[] equipe = { 40, 75, 12 };
            SoignerEquipe(equipe);
            Console.WriteLine("{0} {1} {2}", equipe[0], equipe[1], equipe[2]);
        }

    }

}







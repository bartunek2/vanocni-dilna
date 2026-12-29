namespace VanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Veselé Vánoce!");
            List<string> darky = new List<string>();
            bool neniPracny = true;
            while (neniPracny)
            {
                Console.WriteLine("Co Ježíšek nadělí?");
                string darek = Console.ReadLine();
                if (darek != "")
                    darky.Add(darek);
                else
                    neniPracny = false;
            }
        }
    }
}

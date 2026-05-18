


namespace utca
{

    public class Program
    {
        public static List<Adatok> adatok = new List<Adatok>();

        static void Main(string[] args)
        {
            Beolvas();
            Kiir();
            Feladat3();
            Feladat4();
            Feladat6();
            Feladat7();

        }
        private static void Feladat7()
        {
            Dictionary<string, int> statisztika = new Dictionary<string, int>();
            foreach (var item in adatok)
            {
                if (!statisztika.ContainsKey(item.SoforNeve))
                {
                    statisztika.Add(item.SoforNeve, 1);

                }
                else
                {
                    statisztika[item.SoforNeve]++;
                }
            }
            var rendezett = statisztika.OrderByDescending(s => s.Value).ToList();
            Console.WriteLine($"A legtöbbet vezető sofőr: {rendezett[0].Key}, napok száma: {rendezett[0].Value}");
        }

        private static void Feladat6()
        {
            double haviAtlag = adatok.Average(a => Atlag(a.NapiKilometer, a.NapiFogyasztas));
            Console.WriteLine($"Átlagos fogyasztás: {haviAtlag} liter/100 km");
        }

        public static double Atlag(int megtettkilometer, int fogyasztas)
        {
            if (megtettkilometer <= 0)
            {
                return 0;
            }
            double atlag = (double)fogyasztas / (megtettkilometer / 100);
            return atlag;

        }

        public static void Feladat4()
        {
            //int osszes = autoAdatokKollekcio.Sum(a => a.NapiKilometer);
            //Console.WriteLine($"Az összes megtett kilométer: "+osszes+" km");
            Console.WriteLine("4. feladat: ");
            int osszesKm = 0;
            for (int i = 0; i < adatok.Count; i++)
            {
                osszesKm += adatok[i].NapiKilometer;
            }
            Console.WriteLine($"Az összes megtett kilométer: {osszesKm} km");
        }

        private static void Feladat3()
        {
            int kulonbozoSoforokSzama = adatok
                .Select(a => a.SoforNeve)
                .Distinct()
                .Count();

            Console.WriteLine($"Különböző sofőrök száma: {kulonbozoSoforokSzama}");
        }

        private static void Kiir()
        {
            Console.WriteLine($"Az autó használatban töltött napjainak száma: {adatok.Count}");
        }

        public static void Beolvas()
        {
            StreamReader sr = new StreamReader("GLS.txt");
            while (!sr.EndOfStream)
            {
                Adatok Adatokok = new Adatok(sr.ReadLine());
                adatok.Add(Adatokok);
            }
        }
    }
}

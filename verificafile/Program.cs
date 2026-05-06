namespace verificafile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //esercizio C
            using (StreamWriter sr = new StreamWriter("messaggi_sospetti.csv"))
            using (StreamReader sw = new StreamReader("messaggi.csv"))
            {
                string testo = sw.ReadLine();
                while (testo != null)
                {
                    if (testo == "vince" || testo == "offerta" || testo == "comprare")
                    {
                        if (true)
                        {
                            sr.WriteLine(testo);
                        }
                    }
                }
                testo = sw.ReadLine();
            }



            //esercizio A
            List<string> list = new List<string>() {"Bari", "Cagliari", "Firenze", "Genova", "Milano", "Napoli", "Palermo", "Roma", "Torino","Venezia", "Nazionale"};
            
            using(StreamWriter sww = new StreamWriter("estrazioni.csv"))
            {
                Random r = new Random();
                foreach (string s in list)
                {
                    sww.Write(s);
                for (int i = 0; i < 5; i++)
                {

                        sww.WriteLine("," + r.Next(0, 90));
                }
                sww.WriteLine();
                }
            }

        }
    }
}

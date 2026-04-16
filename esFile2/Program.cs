using System.Data;

namespace eserciziFiles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cartella = "Configurazione";

            string nomeFile = "impostazioni.txt";

            string info = "info_sistema.txt";

            if (!Directory.Exists(cartella))
            {
                Directory.CreateDirectory(cartella);
            }

            string path = Path.Combine(cartella, nomeFile);


            string path2 = Path.Combine(cartella, info);
            string[] lettura = File.ReadAllLines(path2);
            for (int i = 0; i < lettura.Length; i++)
            {
                Console.WriteLine(lettura[i]);
            }
            DateTime oralocale = DateTime.Now;
            string Utente;
            string Sistema;
            string Risoluzione;

            using (StreamReader sr = new StreamReader(path2))
            {
                Utente = sr.ReadLine();
                Sistema = sr.ReadLine();
                Risoluzione = sr.ReadLine();
            }

            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine("[SESSION START] " + oralocale);
                sw.WriteLine("Utente " + Utente);
                sw.WriteLine("Sistema " + Sistema);
                sw.WriteLine("Risoluzione " + Risoluzione);
                sw.WriteLine("Lingua = IT");
                sw.WriteLine("Livello = ADMIN");
                sw.WriteLine("Autosave = ATTIVO");
            }

            for(int i = 0; i < lettura.Length; i++)
            {
                Console.WriteLine(lettura[i]);
            }

        }
    }
}

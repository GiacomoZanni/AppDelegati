namespace appdelegati
{
    public delegate void MessaggioHandler(string messaggio);
    public class Editore
    {
        public event MessaggioHandler NotificaEvento;

        public void AvviaLavoroImportante()
        {
            Console.WriteLine("\nEditore: Avvio un lavoro importante...");
            Thread.Sleep(500);
            SollevaEvento("Lavoro importante completato!");
            NotificaEvento?.Invoke("Lavoro importante completato!");
        }

        protected virtual void SollevaEvento(string messaggio)
        {
            Console.WriteLine("Editore: Invoco l'evento...");
            NotificaEvento?.Invoke(messaggio);
        }
    }
    public class Sottoscrittore
    {
        private string _nome;

        public Sottoscrittore(string nome)
        {
            this._nome = nome;
        }
        public void GestisciNotifica(string messaggio)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Sottoscrittore Giacomo: Forza Milan");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MessaggioHandler gestoreSingolo = new MessaggioHandler(StampaSuConsole);
            Console.WriteLine("========== Delegato Semplice ==========");
            gestoreSingolo("Rondo e Shiva come Inter e Milan");
            gestoreSingolo += StampaSuFileFinta;
            Console.WriteLine("\n========== Delegato Multicast ==========");
            gestoreSingolo("Ho pozioni viola come in Clash Royale");
            gestoreSingolo -= StampaSuConsole;
            Console.WriteLine("\n========== Delegato dopo la rimozione ==========");
            gestoreSingolo("Avete preso più shot degli ubriachi");
            Editore editore = new Editore();
            Sottoscrittore s1 = new Sottoscrittore("A");
            Sottoscrittore s2 = new Sottoscrittore("B");
            editore.NotificaEvento += s1.GestisciNotifica;
            editore.NotificaEvento += s2.GestisciNotifica;
            editore.AvviaLavoroImportante();
        }

        public static void StampaSuConsole(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Console Handler: {msg}");
            Console.ResetColor();
        }

        public static void StampaSuFileFinta(string msg)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"Secondo Console Handler: {msg}");
            Console.ResetColor();
        }
    }
}
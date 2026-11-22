namespace ProgramowanieObiektoweLAB4
{
    internal class Robot
    {
        public string Nazwa { get; }
        public int Energia { get; private set; }
        public int LiczbaAkcji {  get; private set; }

        public Robot(string nazwa, int energiaPoczatkowa) {

            if (string.IsNullOrWhiteSpace(nazwa)) {
                throw new ArgumentNullException(
                    "Nazwa nie możę być pusta",
                    nameof(nazwa)); 
            }

            string poprawnaNazwa = nazwa.Trim();

            if(poprawnaNazwa.Length < 2) {
                throw new ArgumentException(
                    "Nazwa musi mieć co najmniej 2 znaki",
                    nameof(nazwa));
            }

            if(energiaPoczatkowa < 0 || energiaPoczatkowa > 100) {

                throw new ArgumentOutOfRangeException(
                    "Energia początkowa musi należeć do zakresu 0-100",
                    nameof(energiaPoczatkowa));

            }

            Nazwa = poprawnaNazwa;
            Energia = energiaPoczatkowa;
            LiczbaAkcji = 0;

        }//koniec konstruktora

        public void Doladuj(int jednostki)
        {
            if(jednostki < 1 || jednostki > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(jednostki),
                    "Doładowanie musi należeć do zakresu od 1 do 100");
            }

            Energia = Math.Min(100, Energia + jednostki);

        }

        public virtual void WyswietlStan()
        {
            Console.WriteLine($"{Nazwa}\tEnergia: {Energia} \t Akcje: {LiczbaAkcji}");
        }


        protected bool SprobujWykonacAkcje(int koszt)
        {
            if(koszt <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(koszt),
                    "Koszt akcji musi być większy od zera!");
            }
            if (Energia < koszt)
            {
                return false;
            }

            Energia -= koszt;
            LiczbaAkcji++;
            return true;
        }

        public virtual void WykonajAkcje()
        {
            if (SprobujWykonacAkcje(10))
            {
                Console.WriteLine($"{Nazwa} : wykonano kontrolę terenu.");

            }
            else { Console.WriteLine($"{Nazwa}: za mało energii na kontrolę terenu"); 
            }


    }
}

namespace ProgramowanieObiektoweLAB4
{
    internal class Projektor : Urzadzenie
    {
        public int GodzinyWyswietlania { get; }
        public Projektor(string nazwa, int godzinyWyswietlania): base(nazwa)
        {
            if (godzinyWyswietlania > 1000)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(godzinyWyswietlania),
                    "Czas pracy lampy projektora został przekroczony");
            }
            GodzinyWyswietlania = godzinyWyswietlania;
        }
       // public void ViewProjektor()
        //{
          //  View();
            //Console.WriteLine($"Czas pracy lampy: {GodzinyWyswietlania}");        
        //}
        
        //public override void View()
        //{
          //  base.View();
           // Console.WriteLine($"Czas pracy lampy: {GodzinyWyswietlania}");
        //}

    }
}

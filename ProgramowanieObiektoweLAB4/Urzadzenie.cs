namespace ProgramowanieObiektoweLAB4
{
    internal class Urzadzenie
    {
        public string Nazwa { get; }


        public Urzadzenie(string nazwa) {
            if  (string.IsNullOrWhiteSpace(nazwa)){
                throw new ArgumentException("Nazwa nie może być pusta");
            }
            Nazwa = nazwa.Trim();
        } 
        public void View()
        {
            Console.WriteLine($"Nazwa urządzenia: {Nazwa}");
        }
    }
}

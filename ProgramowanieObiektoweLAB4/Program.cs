using ProgramowanieObiektoweLAB4;

//Projektor projektor = new Projektor("projektor1",20);
//projektor.View();

Robot[] robots =
{
    new Robot("Robot 1", 30),
    new Robot("Robot 2", 90),
    new Robot("Robot 3", 100),
};

Console.WriteLine("stan początkowy floty robotów:");
foreach (Robot item in robots)
{
    item.WyswietlStan();
}


robots[0].WykonajAkcje();

Console.WriteLine("stan początkowy floty robotów:");
foreach (Robot item in robots)
{
    item.WyswietlStan();
}

//robots[0].Doladuj(1000);
//Console.WriteLine("stan floty robotów:");
//foreach (Robot item in robots)
//{
//    item.WyswietlStan();
//}
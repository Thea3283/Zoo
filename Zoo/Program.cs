namespace Zoo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Opretter dyr, giver dem properties, kommer dem i et bur

            //Elephants:
            //Vi der nød til at sige Animal elephant1 = new Elephant(); i stedet for Animal elephant1 = new Animal(); pga Animal er en abtract klasse
            Animal elephant1 = new Elephant();
            elephant1.Name = "Dumbo";
            elephant1.Species = "Asian Elephant";
            elephant1.Birthdate = new DateTime(2019, 6, 25);
            Animal elephant2 = new Elephant("Babar", "African bush elephant", new DateTime(1991, 12, 9));

            List<Animal> elephants = new List<Animal>();
            Enclosure savane1 = new Enclosure("Elephant Vally", 1000, elephants);
            savane1.AddAnimal(elephant1);
            savane1.AddAnimal(elephant2);

            //Lions:
            Animal lion1 = new Lion("Mufasa", "African lion", new DateTime(2019, 7, 14));
            Animal lion2 = new Lion("Luna", "Africal lion", new DateTime(2014, 9, 27));
            Animal lion3 = new Lion("Saskii", "African lion", new DateTime(2025, 2, 14));
            Animal lion4 = new Lion("Sasbo", "Africal lion", new DateTime(2025, 2, 14));

            List<Animal> lions = new List<Animal>();
            Enclosure savane2 = new Enclosure("The lion's gape", 1800, lions);
            savane2.AddAnimal(lion1);
            savane2.AddAnimal(lion2);
            savane2.AddAnimal(lion3);
            savane2.AddAnimal(lion4);

            //Penguins:
            Animal penguin1 = new Penguin("Pingu", "Magellanic penguin", new DateTime(2015, 8, 16));
            Animal penguin2 = new Penguin("Pepci", "Snares penguin", new DateTime(2020, 11, 1));
            Animal penguin3 = new Penguin("Peppy", "Magellanic penguin", new DateTime(2018, 4, 20));
            Animal penguin4 = new Penguin("Penny", "Magellanic penguin", new DateTime(2018, 4, 20));
            Animal penguin5 = new Penguin("Peter", "Snares penguin", new DateTime(2022, 8, 28));

            List<Animal> penguins = new List<Animal>();
            Enclosure iceySavana = new Enclosure("Pengiun zone", 1200, penguins);
            iceySavana.AddAnimal(penguin1);
            iceySavana.AddAnimal(penguin2);
            iceySavana.AddAnimal(penguin3);
            iceySavana.AddAnimal(penguin4);
            iceySavana.AddAnimal(penguin5);


            List<Enclosure> enclosures = new List<Enclosure>();

            //Vi opretter nogle ZooKeepers
            ZooKeeper zooKeeperElephant = new ZooKeeper("Ali", 32, savane1);
            ZooKeeper zooKeeperElephant2 = new ZooKeeper("Albert", 29, savane1);
            ZooKeeper zooKeeperLion = new ZooKeeper("Hanna", 45, savane2);
            ZooKeeper zooKeeperLion2 = new ZooKeeper("James", 26, savane2);
            ZooKeeper zooKeeperPenguin = new ZooKeeper("Olli", 30, iceySavana);
            ZooKeeper zooKeeperPenguin2 = new ZooKeeper("Kent", 59, iceySavana);
            ZooKeeper zooKeeperPenguinStudent = new ZooKeeper("Lizzy", 21, iceySavana);


            //Vi opretter en Zoo og kommer burene ind i zoo'en
            Zoo zoo = new Zoo("Big mini zoo", enclosures);
            zoo.AddEnclosure(savane1);
            zoo.AddEnclosure(savane2);
            zoo.AddEnclosure(iceySavana);

            //En menu til at vise at vi kan udskrive ting
            bool runMenu = true;
            do
            {
                Console.Clear();
                Console.WriteLine("0. Exit");
                Console.WriteLine("1. List of animals");
                Console.WriteLine("2. Enclosurs");
                int input = Convert.ToInt32(Console.ReadLine());
                switch (input)
                {
                    case 0:
                        runMenu = false;
                        break;
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Here is a list of all the animals in the zoo");
                        zoo.ListAllAnimals();
                        Console.ReadKey();
                        break;
                    case 2:
                        Console.Clear();
                        int enclosureNumber = 1;
                        foreach (var enclosure in enclosures)
                        {
                            Console.WriteLine($"{enclosureNumber}. {enclosure.Name}");
                            enclosureNumber++;
                            enclosure.ListAnimal();
                        }
                        Console.ReadKey();
                        break;
                }
            }
            while (runMenu);

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class ZooKeeper
    {
        //Construtors
        public ZooKeeper()
        {
            
        }
        public ZooKeeper(string name, int age, Enclosure enclosure)
        {
            Name = name;
            Age = age;
            AssignedEnclosure = enclosure;
        }
        //Properties til ZooKeeper, get set til indkapsling yay
        public string Name { get; set; }
        public int Age { get; set; }
        public Enclosure AssignedEnclosure { get; set; }

        //En methode der skriver at dyrepasseren giver dyrende mad
        public void FeedAnimals()
        {
            Console.WriteLine($"{Name} is feeding the animale in {AssignedEnclosure}");
        }
        //En methode der skriver at dyrepasserne gør rent i buret
        public void CleanEnclosure()
        {
            Console.WriteLine($"{Name} is cleaning {AssignedEnclosure}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Zoo
    {
        //Construrters
        public Zoo() 
        { 

        }
        public Zoo(string name, List<Enclosure> enclosures)
        {
            Name = name;
            Enclosures = enclosures;
        }
        //Properties til Zoo, get set til indkapsling yay
        public string Name { get; set; }
        public List<Enclosure> Enclosures { get; set; }

        //En methode der tilføjer et bur til Enclosures
        public void AddEnclosure(Enclosure enclosure)
        {
            Enclosures.Add(enclosure);   
        }

        //En methode der udskriver en liste af alle dyre i alle burer (hvis et dyr ikke et tilføjet til et bur bliver det ikke udskrevet, lev med det)
        public void ListAllAnimals()
        {
            foreach (var enclosure in Enclosures)
            {
                foreach (var animal in enclosure.Animals)
                {
                    Console.WriteLine($"Name: {animal.Name}\nAge: {animal.GetAge()}\nSpecies: {animal.Species}\n");
                }
            }
        }
    }
}

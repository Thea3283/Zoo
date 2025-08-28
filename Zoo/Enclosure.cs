using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Enclosure
    {
        // Construters
        public Enclosure()
        {
            
        }
        public Enclosure(string name, int size, List<Animal> animals)
        {
            Name = name;
            Size = size;
            Animals = animals;
        }
        //Properties til Enclosure, get set til indkapsling yay
        public string Name { get; set; }
        public int Size { get; set; }
        public List<Animal> Animals { get; set; }
        
        //En methode der tilføjer et dyre til Animals listen
        public void AddAnimal(Animal animal)
        {
            Animals.Add(animal);
        }
        //En methode der fjerner et dyre fra Animals listen
        public void RemoveAnimal(Animal animal)
        {
            Animals.Remove(animal);
        }
        //En methode der udskriver Animals listen
        public void ListAnimal()
        {
            foreach (Animal animal in Animals)
            {
                Console.WriteLine($"Name: {animal.Name}\nAge: {animal.GetAge()}\nSpecies: {animal.Species}\n");
            }
        }
    }
}

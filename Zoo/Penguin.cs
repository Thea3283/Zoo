using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Penguin : Animal
    {
        public Penguin()
        {

        }
        //Her arver vi også fra Animals/vores "base"
        public Penguin(string name, string species, DateTime birthdate) : base(name, species, birthdate)
        {

        }
        //Henter en methode fra Animal og overskriver den til at passe til denne klasse (polymofi, yay)
        public override void MakeSound()
        {
            Console.WriteLine("Noot Noot");
        }
        //Opretter specifike methoder til de forskelige klasser her er det "at dykke"
        public void Dive()
        {
            Console.WriteLine("Penguin are swimming");
        }
    }
}

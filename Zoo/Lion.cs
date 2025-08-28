using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    /*
     * Her nedarver klassen Lion fra klassen Animal
     * Det betyder at Lion arver/får eneskaber fra Animal
     * Methoder, properties osv.
     * Dette er med til at gøre at koden bliver:
     * Letter at overskue, mere dynamisk og minder gentagende
     * Da vi skal bruge mange af de samme eneskaber i de forskellige dyrs klasser har vi bare samllet det i Animals
     */
    internal class Lion : Animal
    {
        public Lion()
        {

        }
        //Her arver vi også fra Animals/vores "base"
        public Lion(string name, string species, DateTime birthdate) : base(name, species, birthdate)
        {

        }
        //Henter en methode fra Animal og overskriver den til at passe til denne klasse (polymofi, yay)
        public override void MakeSound()
        {
            Console.WriteLine("Rawr!!");
        }

        //Opretter specifike methoder til de forskelige klasser her er det "at lege"
        public void Playing()
        {
            Console.WriteLine("Lion are playing");
        }
    }
}

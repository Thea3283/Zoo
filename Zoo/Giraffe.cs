using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Giraffe : Animal
    {
        public Giraffe()
        {

        }
        //Her arver vi også fra Animals/vores "base"
        public Giraffe(string name, string species, DateTime birthdate) : base(name, species, birthdate)
        {

        }
        //Henter en methode fra Animal og overskriver den til at passe til denne klasse (polymofi, yay)
        public override void MakeSound()
        {
            Console.WriteLine("Hmmhm Hmmhm");
        }
    }
}

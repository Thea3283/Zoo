using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Elephant : Animal
    {
        public Elephant()
        {

        }
        //Her arver vi også fra Animals/vores "base"
        public Elephant(string name, string species, DateTime birthdate) : base(name, species, birthdate)
        {
            
        }
        //Henter en methode fra Animal og overskriver den til at passe til denne klasse (polymofi, yay)
        public override void MakeSound()
        {
            Console.WriteLine("Trut trut");
        }
        //Opretter specifike methoder til de forskelige klasser her er det "at tage et støv bad"
        public void DustShower()
        {
            Console.WriteLine("Elephant are taking a dust bath");
        }
    }
}

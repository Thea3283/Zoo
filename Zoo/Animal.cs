using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    /*
     * Klassen Animal er abstrakt
     * Det betyder blandt andet at klassen ikke kan indstandsceres (Animal animal = new Animal())
     * (der er mere til det)
     */
    internal abstract class Animal
    {
        protected Animal()
        {
            
        }
        // controturs til at gøre det "simplere" at lave et Animal
        protected Animal(string name, string species, DateTime birthdate)
        {
            Name = name;
            Species = species;
            Birthdate = birthdate;
        }
        /*
         * Indkapsling hander om at skjule data og kun tillade adgang til dem gennem kontrollerede metoder eller properties
         * Her er _name(feilt) privat hvilket betyder at det ikke kan tilgås ander steder i koden end i denne klasse
         * Det bliver indkapslet i vores properti Name ved brug af get, set (man kan også se de hænger sammen på navngivningen)
         * Så _name bliver tilgået i gennem Name, så når vi laver vores instansiering kan man ikke smide en værdi direkte på _name
         */

        private string _name;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        // Der sker det samme her som oppe i den anden properti dette er bare skjult for at gøre koden mere læselig
        public string Species { get; set; }
        public DateTime Birthdate { get; set; }

        /*
         * Polymorfi betyder fx. at den samme metode kan have forskellig opførsel afhængigt af objektets type
         * Vi har her lavet en methode det "laver dyres lyd", den lyd er forskelig alt efter dyret
         * Derfor er den lavet med "virtual" så den kan overskrives i subklasserne(men stadig være den samme methode, ich?)
         */
        public virtual void MakeSound()
        {

        }
        // En methode der udskriver at dyret spiser (bliver nedarvet til de ander dyre klasser så den kan kaldes der fra)
        public void Eat()
        {
            Console.WriteLine("Eating");
        }
        // En methode der udskriver at dyret sover (bliver nedarvet til de ander dyre klasser så den kan kaldes der fra)
        public void Sleep()
        {
            Console.WriteLine("Sleeping");
        }
        // En methode der udregner dyres alder (bliver nedarvet til de ander dyre klasser så den kan kaldes der fra)
        public int GetAge()
        {
            DateTime date = DateTime.Now;
            int age = date.Year - Birthdate.Year;
            if (Birthdate > date.AddYears(-age))
            {
                age--;
            }
            return age;
        }
    }
}

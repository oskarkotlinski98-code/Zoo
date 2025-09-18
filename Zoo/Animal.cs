using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    
    public class Animal
    {
        public string Name;
        private string Species;
        public string Diet;

        public Animal(string name, string species, string diet)
        {
            Name = name;
            Species = species;
            Diet = diet;
        }
        public string MakeSound()
        {
            return "Some sound!";
        }
        public string GetSpecies()
        {
            return Species;
        }
    }
}

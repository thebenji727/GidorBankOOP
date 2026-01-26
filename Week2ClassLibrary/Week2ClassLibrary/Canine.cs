using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2ClassLibrary
{
    public class Canine : Mammal
    {
        public string Breed { get; set; }
        public Human? Owner { get; private set; }
        public Canine() : base()
        {
            Breed = "Mixed";
        }
        public Canine(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }
        public void SetOwner(Human owner)
        {
            Owner = owner;
        }
        public override string Speak()
        {
            return $"{Name} barks!";
        }
        public override string Describe()
        {
            return $"{Name} is a {Breed} dog, age {Age}.";
        }
        public override string Interact(Mammal other)
        {
            return $"{Name} sniffs {other.Name}.";
        }
    }
}

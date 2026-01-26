using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2ClassLibrary
{
    public class Human : Mammal
    {
        public string Job { get; set; }
        public Canine? Pet { get; private set; }
        public Human() : base()
        {
            Job = "Unemployed";
        }
        public Human(string name, int age, string job) : base(name, age)
        {
            Job = job;
        }
        public void Adopt(Canine dog)
        {
            Pet = dog;
            dog.SetOwner(this);
        }
        public string WalkPet()
        {
            if (Pet == null) return $"{Name} has no pet to walk.";
            return $"{Name} walks {Pet.Name}.";
        }
        public override string Speak()
        {
            return $"{Name} says hello.";
        }
        public override string Describe()
        {
            return $"{Name} is a human, age {Age}, job: {Job}.";
        }
        public override string Interact(Mammal other)
        {
            return $"{Name} greets {other.Name}.";
        }
    }
}

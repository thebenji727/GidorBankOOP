using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2ClassLibrary
{
    public class Mammal
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Mammal()
        {
            Name = "Unknown";
            Age = 0;
        }
        public Mammal(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public virtual string Speak()
        {
            return $"{Name} makes a mammal sound.";
        }
        public virtual string Describe()
        {
            return $"{Name} is a mammal, age {Age}.";
        }
        public virtual string Interact(Mammal other)
        {
            return $"{Name} looks at {other.Name}.";
        }
    }
}
}

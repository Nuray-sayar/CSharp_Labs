using System;

namespace AnimalApp
{
    public class Animal
    {
        public string Name;
        public int Age;

        public Animal(string animalName, int animalAge)//C
        {
            Name = animalName;
            Age = animalAge;
            Console.WriteLine("Animal constructor");
        }

        public void Eat()
        {
            Console.WriteLine($"{Name} is eating");
        }

        public virtual void MakeSound()
        {
            Console.WriteLine("Some sound");
        }
    }

    public class Dog : Animal
    {
        public string Breed;

        public Dog(string dogName, int dogAge, string dogBreed) : base(dogName, dogAge)
        {
            Breed = dogBreed;
            Console.WriteLine("Dog constructor");
        }

        public void Fetch()
        {
            Console.WriteLine($"{Name} brings that ball back.");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Woof!");
        }
    }

    public class Cat : Animal
    {
        public Cat(string catName, int catAge) : base(catName, catAge)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Meow");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Dog myDog = new Dog("Karabaş", 3, "Kangal");
            Cat myCat = new Cat("Tekir", 2);

            myDog.Eat();
            myDog.Fetch();

            Animal[] animals = { myDog, myCat };

            foreach (Animal animal in animals)
            {
                animal.MakeSound();
            }
        }
    }
}
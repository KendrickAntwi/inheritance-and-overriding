using System;

/*
 * Name: Kendrick Antwi
 * Date: 7/19/2026
 * Assignment: SDC220 Performance Assessment - Inheritance & Overriding
 *
 * Cat class.
 * This is a derived class representing a Cat, which extends the Animal
 * base class. In addition to the inherited Name and Legs properties, a
 * Cat has a Sound property. This class overrides the base class's
 * printAnimal function to also include the Cat's sound in the output.
 */
public class Cat : Animal
{
    // Property
    public string Sound { get; set; }

    // Constructor
    public Cat(string name, int legs, string sound) : base(name, legs)
    {
        Sound = sound;
    }

    // Override of the base class's printAnimal function
    public override void printAnimal()
    {
        Console.WriteLine(
            "The Cat's name is {0}, it has {1} legs and is making a {2} sound.",
            Name, Legs, Sound);
    }
}
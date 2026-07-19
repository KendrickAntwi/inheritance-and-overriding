using System;

/*
 * Name: Kendrick Antwi
 * Date: 7/19/2026
 * Assignment: SDC220 Performance Assessment - Inheritance & Overriding
 *
 * Animal class.
 * This is the base class representing a generic animal. It stores the
 * animal's name and number of legs, and provides a function to print
 * that information to the console.
 */
public class Animal
{
    // Properties
    public string Name { get; set; }
    public int Legs { get; set; }

    // Constructor
    public Animal(string name, int legs)
    {
        Name = name;
        Legs = legs;
    }

    // Function to print the Animal's information to the console
    public virtual void printAnimal()
    {
        Console.WriteLine("The Animal's name is {0} and it has {1} legs.",
            Name, Legs);
    }
}
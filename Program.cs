using System;

/****************************************************
 * Name: Kendrick Antwi
 * Date: 7/19/2026
 * Assignment: SDC220 Performance Assessment - Inheritance & Overriding
 *
 * Main application class.
 */
public class Program
{
    static void Main(string[] args)
    {
        // Print a header line
        Console.WriteLine("Kendrick Antwi - Week 5 PA - Inheritance & Overriding\n");

        // Create an instance of each class
        Animal animal = new Animal("Roo", 2);
        Cat cat = new Cat("Fluffy", 4, "meow");

        // Print each object's properties using printAnimal
        animal.printAnimal();
        cat.printAnimal();

        // Update the properties of each instance to different values
        animal.Name = "Flipper";
        animal.Legs = 0;

        cat.Name = "Garfield";
        cat.Sound = "I'm HUNGRY";

        // Print each object's properties again using printAnimal
        animal.printAnimal();
        cat.printAnimal();
    }
}
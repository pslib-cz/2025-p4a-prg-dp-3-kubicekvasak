// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;
using System.Threading;

namespace GamePattern
{
    public abstract class Monster
    {
        public abstract void Attack();
    }
    
    public class Bear : Monster
    {
        public override void Attack() => Console.WriteLine("!!! Z křoví vyskočil MEDVĚD a řve!");
    }

    public class Demon : Monster
    {
        public override void Attack() => Console.WriteLine("!!! Ze stínu se vynořil OHNIVÝ DÉMON!");
    }

    public class Alien : Monster
    {
        public override void Attack() => Console.WriteLine("!!! Přibližuje se zelený UUFON s laserem!");
    }
    
    public abstract class Location
    {
        public abstract void Enter();
        
        public abstract Monster CreateMonster();
    }
    
    public class Forest : Location
    {
        public override void Enter() => Console.WriteLine(">>> Vstupuješ do temného hvozdu.");
        
        public override Monster CreateMonster()
        {
            return new Bear();
        }
    }
    public class LavaCave : Location
    {
        public override void Enter() => Console.WriteLine(">>> Vstupuješ do lávové jeskyně.");
        
        public override Monster CreateMonster()
        {
            return new Demon();
        }
    }

    public class MoonSurface : Location
    {
        public override void Enter() => Console.WriteLine(">>> Přistál jsi na Měsíci.");

        public override Monster CreateMonster()
        {
            return new Alien();
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            List<Location> possibleLocations = new List<Location>
            {
                new Forest(),
                new LavaCave(),
                new MoonSurface()
            };

            Random random = new Random();

            Console.WriteLine("=== HRA ZAČÍNÁ: Factory Method ===");

            while (true)
            {
                Location currentLocation = possibleLocations[random.Next(possibleLocations.Count)];
                
                currentLocation.Enter();

                Thread.Sleep(1000); 
                
                Monster enemy = currentLocation.CreateMonster();
                
                enemy.Attack();

                Console.WriteLine(".\n");
                Thread.Sleep(2000);
            }
        }
    }
}
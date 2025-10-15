using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpA2PetSim
{
    public enum Level
    {
        ONE,
        TWO, 
        THREE, 
        FOUR, 
        FIVE,
    }
    public class Wagon : Pet // Who would've guessed!
    {
        // Constructor / Destructor
        public Wagon(string name) : base(name) 
        {
            Progression = 0;
            Level = Level.ONE;
        }
        ~Wagon()
        {
            Console.WriteLine("Your wagon, {0}, has exploded, unfortunately",this.Name);
        }

        // Progress Constants - used to check if a Wagon has enough experience to evolve
        public const int L2 = 150;
        public const int L3 = 350;
        public const int L4 = 500;
        public const int L5 = 800;

        // Members
        private int _progression;
        public int Progression
        {
            get => _progression; set => _progression = value;
        }
        private Level _level;
        public Level Level
        {
            get => _level; set => _level = value;
        }

        // Wagon Actions - Overrides of Pet
        #region Wagon Overrides
        public override void Feed(int FoodToAdd)
        {// Wagons eat coins which is also tied to their experience neede to evolve
            if (Player.Money > FoodToAdd)
            {
                base.Feed(FoodToAdd);
                Player.Money -= FoodToAdd;
                Progression += FoodToAdd;
                CheckLevelUp();
            }
            else
            {
                Console.WriteLine("You don't have enough money to feed your wagon!");
            }
        }

        public override void Walk(int HappinessToAdd)
        {
            base.Walk(HappinessToAdd);
            Console.WriteLine("You walked around town with your wagon, {0}!",Name);
            
            // Walking around town gives the player a random chance to make a sale
            Random random = new Random();
            int chanceEncounter = random.Next(3);
            if (chanceEncounter == 0)
            {
                Console.WriteLine("You caught someone's eye on your walk, they bought some merchandise!");
                int newSale = random.Next(10) + 21;
                Player.Money += newSale; // Gain a random amount of money from 20-30
                Console.WriteLine("You got {0} coins!", newSale);
            }
        }

        public override void Wash(int HygieneToAdd)
        {// Only adds a new message
            base.Wash(HygieneToAdd);
            Console.WriteLine("You cleaned your wagon, {0}! They look good as new!",Name);
        }

        public override void Heal(int HealthToAdd)
        {
            base.Heal(HealthToAdd);
            Console.WriteLine("You repaired your wagon, {0}! They're feeling better!",Name);
        }
        public override void Spiff(int AppearanceToAdd)
        {
            if (Player.Money > 20)
            {
                base.Spiff(AppearanceToAdd);
                Player.Money -= 20;
                Console.WriteLine(GenerateSpiffText());
                Console.WriteLine("It costed 20 coins!");
            }
        }
        #endregion

        // Display
        public void DisplayStats()
        {
            int expToNextlevel = 150;
            switch (Level)
            {
                case Level.ONE: 
                    expToNextlevel = L2;
                    break;
                case Level.TWO:
                    expToNextlevel = L3;
                    break;
                case Level.THREE:
                    expToNextlevel = L4;
                    break;
                case Level.FOUR:
                case Level.FIVE:
                    expToNextlevel = L5;
                    break;
            }
            Console.WriteLine("{0}'s Stats");
            Console.WriteLine("=====================");
            Console.WriteLine("Level: {0}",Level.ToString());
            Console.WriteLine("Progresion: {0}/{1}",Progression,expToNextlevel);
            Console.WriteLine("=====================");
            Console.WriteLine("Hunger: {0}/{1}", Hunger,MaxScale);
            Console.WriteLine("Happiness: {0}/{1}", Happiness, MaxScale);
            Console.WriteLine("Health: {0}/{1}", Health, MaxScale);
            Console.WriteLine("Hygiene: {0}/{1}", Hygiene, MaxScale);
            Console.WriteLine("Appearance: {0}/{1}", Appearance, MaxScale);
            Console.WriteLine("======================");
        }

        #region Supplementary functions
        private string GenerateSpiffText()
        {// Gives a sense of uniqueness everyime the player takes the "Spiff" Action
            Random random = new Random();
            int randomText = random.Next(5);
            // Chooses from a random set of texts to display to the user
            switch (randomText)
            {
                case 0:
                    return "You added a new coat of paint to your wagon!";
                case 1:
                    return "You sanded down the splinters on your wagon, they're looking extra polished!";
                case 2:
                    return "You added a new wood finish to your wagon, they're really shining today!";
                case 3:
                    return "You put some nice decor on your wagon, it's sure to catch some eyes!";
                case 4:
                    return "You put googly eyes and a mustached on the front of you wagon, it's got some personality!";
                default:
                    return "Your wagon's all spiffed up!";
            }
        }
        private void CheckLevelUp()
        {// This function checks if you have enough progression points to get to the next level
            switch (Level)
            {
                case Level.ONE:
                    if (Progression >= Wagon.L2)
                    {
                        Console.WriteLine("Your wagon, {0}, leveled up! It's now level 2!", Name);
                        Level = Level.TWO;
                        MaxScale += 50;
                    }
                    break;
                case Level.TWO:
                    Console.WriteLine("Your wagon, {0}, leveled up! It's now level 3!", Name);
                    Level = Level.THREE;
                    MaxScale += 50;
                    break;
                case Level.THREE:
                    Console.WriteLine("Your wagon, {0}, leveled up! It's now level 4!", Name);
                    Level = Level.FOUR;
                    MaxScale += 50;
                    break;
                case Level.FOUR:
                    Console.WriteLine("Your wagon, {0}, leveled up! It's now level 5!", Name);
                    Level = Level.TWO;
                    MaxScale += 50;
                    break;
            }
        }
        #endregion
    }
}

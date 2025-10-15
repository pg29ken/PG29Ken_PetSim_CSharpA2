using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpA2PetSim
{
    public static class Player // Using static because there should only ever be one player and all references to members of 'Player' will refer to the one Player
    {
        // Members
        private static string name = "Geraldo";
        public static string Name
        {
            get => name; set => name = value;   
        }
        private static int _money;
        public static int Money
        {
            get => _money; set => _money = value;
        }
        private static int actions;
        public static int Actions
        {
            get => actions; set => actions = value; 
        }

        // Functions
        public static void PotionSelling(Wagon myWagon)
        {
            Random random = new Random();
            int moneyEarned = DetermineMinimumEarnings(myWagon) + random.Next(DetermineRange(myWagon));
        }

        private static int DetermineMinimumEarnings(Wagon myWagon)
        {
            // Always returns the highest amount according to the player's wagon level
            switch (myWagon.Level)
            {
                case Level.ONE:
                    return 25;
                case Level.TWO:
                    return 50;
                case Level.THREE:
                    return 75;
                case Level.FOUR:
                    return 100;
                case Level.FIVE:
                    return 125;
                default:
                    return 999; // Theoretically default should never occur -> if for some reason it does occur it'll be indicated by the unusually large sum returned to the player
            }
        }
        private static int DetermineRange(Wagon myWagon)
        {// Determine the upper range of your potion selling profits based on the external apperance of your cart
            return myWagon.Hygiene / 4 + myWagon.Appearance / 4;
        }

        public static void DisplayCoins()
        {// Display for UI
            Console.WriteLine("=====================");
            Console.WriteLine("{0}'s balance: {1}", name, _money);
            Console.WriteLine("=====================");
        }

    }
}

// @ Copyright Ken Arigo - VFS 2025-2026
// How to Train your Wagon - A funny twist on Pet Simulators

namespace CSharpA2PetSim
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Program
            Beginnings();
            Wagon newWagon = new Wagon("Barry");

            while (Player.Actions > 0) // Day Cycle
            {

            }
        }

        static void Game()
        {
            // This is the actual game

            //Variables
            string wagonName;

        Naming:
            Console.Clear();
            Console.WriteLine("You realize that you either didn't remember their name or can't pronounce it");
            Console.Write("Instead you think you'll call them...:");
            wagonName = Console.ReadLine();
            if (wagonName == null || wagonName == "")
            {
                Console.WriteLine("You think a little longer about what to call them...");
                WaitForEnter();
                goto Naming;
            }
            Wagon wagon = new Wagon(wagonName);
            Console.WriteLine("\"Alright {0}, we're gonna be rich\" You say confidently",wagon.Name);
            Console.WriteLine("\"Hey, that's not my name\" They reply slightly annoyed.");
            Console.WriteLine("\"Goodnight {0}, gotta be well rested to sell well tomorrow.\" You call out before tucking yourself into your sleeping bag.",wagon.Name);
            Console.WriteLine("\"I said that's not my name! I will curse your bloodline I swear it!\" declares {0}", wagon.Name);
            Console.WriteLine("Press enter to start your first day of taking care of {0}, the evil overlord residing in your wagon.");
            Console.ReadLine();

            //Game logic here
            // 2 Actions per day
            // Depleting stats per day for the wagon
            // After two actions spent, breif summary of the day at the end of the day
            // Make random dialogues for the end of the day that you have with your wagon (low priority)
            // Next day with 2 actions to spend
        }

        #region Beginning Story
        static void Beginnings()
        {
            // Variables
            string name;
            Player.Money = 154;

            // Introductory story
            Console.Clear();
            Player.DisplayCoins();
            Console.WriteLine("It's been a long time coming and you've finally saved up enough coin to start your potion selling business.");
            Console.WriteLine("Your partner in crime, your cousin Martin, has agreed to be your supplier!");
            Console.WriteLine("Together you'll make it big! Probably...");
            WaitForEnter();
        YourName:
            Console.Clear();
            Player.DisplayCoins();
            Console.WriteLine("Nevertheless, you go to the Merchant's guild to register. On the document you write your name:");
            Console.Write("Your name: ");
            name = Console.ReadLine();
            if (name == null || name == "")
            {
                Console.WriteLine("You stare at the blank line where you must write your name...");
                WaitForEnter();
                goto YourName;
            }else
            {
                Player.Name = name;
            }
            Console.Clear();
            Player.Money = 54;
            Player.DisplayCoins();
            Console.WriteLine("\"Congratulations, {0}, on your joining the Merchant's Guild!\" The receptionist cheers as they hand you your copy of the documents, \"Best of luck! *and the registration fee is non-refundable*\"");
            Console.WriteLine("You march out of the Merchant's Guild with significantly less coin in your pouch and make your way to the wagon seller, hoping the winds will bless you with a good deal");
            Console.WriteLine("Press Enter to go to the wagon seller");
            Console.ReadLine();
            WagonSeller();
        }

        static void WagonSeller()
        {
            Console.Clear();
            Player.DisplayCoins();
            Console.WriteLine("You enter the wagon seller's shop, and to your disdain nearly every wagon is way over your budget...");
            Console.WriteLine("Finally you make it to the used section, finding an array of old, rickity, closer to planks nailed on wheels, wagons.");
            Console.WriteLine("However, at the very back of the store, there it is... A perfectly... average though budget-fitting wagon!");
            Console.WriteLine("There really was nothing to note about the wagon other than how it would perfectly deplete your coin purse to 0, however beggers can't be choosers!");
            Console.WriteLine("You go up to the wagon seller and empty the rest of your savings onto his counter, a perfect 54 coins.");
            Player.Money = 0;
            FirstDay();
        }

        static void FirstDay()
        {
            Console.Clear();
            Player.DisplayCoins();
            Console.WriteLine("You roll out of the shop with your brand new wagon, and you and Martin get all of your stock ready.");
            Console.WriteLine("Press Enter to set out on your first day of potion selling.");
            Console.ReadLine();

            Player.Money += 30;
            Console.Clear();
            Player.DisplayCoins();
            Console.WriteLine("You venture out from your town to fulfill your new role as a travelling merchant!");
            Console.WriteLine("The first day of potion selling was... pretty mediocre! After you split up the shares you were left with 30 coins to your name");
            Console.WriteLine("Martin returns to... somewhere, he didn't specify anything other than that he'd return tomorrow morning with new stock!");
            Console.WriteLine("You decide to hunker down on a friendly looking spot a few paces away from the path.");
            Console.WriteLine("Press enter to setup camp.");
            Console.ReadLine();

            Console.Clear();
            Player.DisplayCoins();
            Console.WriteLine("You set up camp, and right as you were ready to call it a night, a voice pierces the silence.");
            Console.WriteLine("\"No, no, no! How could this be!\" A voice shrieked out");
            Console.WriteLine("You look around frantically, but find yourself alone.");
            Console.WriteLine("\"You've ruined my plans! I'll make you pay for this!\" The voice cried out again.");
            Console.WriteLine("You look around frantically, but again, you find yourself alone. The area empty apart from yourself and the wagon.");
            Console.WriteLine("\"Over here genius!\" You hear the voice, emanate from... your wagon?");
            Console.WriteLine("\"How could a being such as myself fall from such grace! And after I've found a suitable host too!\" It cries out in agony");
            Console.WriteLine("\"Hey, uh... is this my wagon talking to me?\" You look dumbfounded at the source of the noise");
            Console.WriteLine("\"I'm no mere 'wagon' mortal! I am the embodiment of evil! The end of mankind! The ruler of...\" The voice continues though you're too shocked at the absurd situation to catch anything he's saying");
            Console.WriteLine("Press Enter to handle your strange and new situation");
            Console.ReadLine();
            NewWagon();
        }

        static void NewWagon()
        {
            // Variables
            string acceptOffer;
        Deal:
            Console.Clear();
            Player.DisplayCoins();
            Console.WriteLine("After some time of your, now talking, wagon trying to convince you of their status as an evil overlord who attempted to enter the " +
                "mortal realm by possessing a suitable host and accidentally possessed your wagon instead, you come to a surprisingly mutually beneficial agreement.");
            Console.WriteLine("You repeat the terms he listed out, \"As long as I make sure you're well maintained until you restore you're otherworldly power you'll promise to grant me riches beyond my imagintation?\"");
            Console.WriteLine("\"Precisely\" They respond");
            Console.WriteLine("\"And if I don't then the destruction of your vessel will set you back a century in your progress towards your goals, in which, when you finally manage to return to power, you will specifically hunt down my bloodline first.\" You respond");
            Console.WriteLine("\"Yes indeed.\" They confirm.");
            Console.WriteLine("\"And for some reason you need to be fed coins to satiate your soul?\" You list out the last term in the agreement they laid out");
            Console.WriteLine("\"Do we have a deal?\" They finally ask");
            Console.WriteLine();

            Console.Write("Do you accept? (Y/N): ");
            acceptOffer = Console.ReadLine();
            if (acceptOffer.ToLower() == "y")
            {
                DealMade();
            }else if (acceptOffer.ToLower() == "n")
            {
                Console.WriteLine("For some reason you feel very compelled to take the offer, making you reconsider...");
                WaitForEnter();
                goto Deal;
            }
            else
            {
                Console.WriteLine("You think for a while about how you should respond to the offer...");
                WaitForEnter();
                goto Deal;
            }
        }

        static void DealMade()
        {
            Console.Clear();
            Console.WriteLine("\"Perfect! Our story will be legendary!\" He proclaims before breaking out into an incredibly stereotypical evil laugh.");
            WaitForEnter();
            Game();
        }

        #endregion
        static void WaitForEnter()
        {// Only for generic enters
            Console.WriteLine("Press enter to continue...");
            Console.ReadLine();
        }
    }
}
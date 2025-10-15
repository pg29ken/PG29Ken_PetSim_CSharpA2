using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace CSharpA2PetSim
{
    
    public abstract class Pet
    {
        // Constructors / Destructors
        public Pet(string name)
        {
            this.Name = name;
            _hunger = 100;
            _happiness = 100;
            _hygiene = 100;
            _health = 100;
            _appearance = 100;
        }
        ~Pet()
        {
            Console.WriteLine(Name + " has exploded, unfortunately.");
        }

        // Stats will all be on a scale based on MinScale and MaxScale, I can change this accordingly if I want my range to change
        private int MinScale = 0; // The MinScale will never change from 0 therefore child classes do not need internal access to it
        protected int MaxScale = 100; // TheMaxScale WILL change according to the pet's level therefore it should be accessible to child classes

        // Name made on creation
        private string _name;
        public string Name { get; private set; }

        // Stats + Getters & Setters
        #region Pet Stats
        protected int _hunger;
        public int Hunger
        {
            get => _hunger;
            set
            { // Keeps hunger within the set range whenever its modified
                _hunger = value;
                CheckRange(ref _hunger);
            }
        }

        protected int _happiness;
        public int Happiness
        {
            get => _happiness;
            set
            {// Keeps happiness within the set range whenever its modified
                _happiness = value;
                CheckRange(ref _happiness);
            }
        }

        protected int _hygiene;
        public int Hygiene
        {
            get => _hygiene;
            set
            {// Keeps hygiene within the set range whenever its modified
                _hygiene = value;
                CheckRange(ref _hygiene);
            }
        }
        protected int _health;
        public int Health
        {
            get => _health;
            set
            {// Keeps health within the set range whenever its modified
                _health = value;
                CheckRange(ref _health);
            }
        }

        protected int _appearance;
        public int Appearance
        {
            get => _appearance;
            set
            {
                _appearance = value;
                CheckRange(ref _appearance);
            }
        }
        #endregion

        // Methods

        // Pet Actions
        // Sets Stats through using the setter to always use the logic checking that its within the min/max range
        #region PetActions
        public virtual void Feed(int FoodToAdd)
        {
            Hunger = _hunger + FoodToAdd;
        }
        public virtual void Walk(int HappinessToAdd)
        {
            Happiness = _happiness + HappinessToAdd;
        }
        public virtual void Wash(int HygieneToAdd)
        {
            Hygiene = _hygiene + HygieneToAdd;
        }
        public virtual void Heal(int HealthToAdd)
        {
            Health = _health + HealthToAdd;
        }
        public virtual void Spiff(int AppearanceToAdd)
        {
            Appearance = _appearance + AppearanceToAdd;
        }
        #endregion
        // Keep Within Range
        private void CheckRange(ref int ValueToCheck) // private function to check if a changed stat is within the Min/Max range
        {
            if (ValueToCheck > MaxScale) ValueToCheck = MaxScale;
            if (ValueToCheck < MinScale) ValueToCheck = MinScale;
        }
    }
}

// Author: Mady Pashibin
// Date: 02/26/2024
// Purpose: Manage character information and methods.


using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;

namespace CharacterGenerator
{
    internal class Character
    {
        private string mName;
        private string mRace;
        private int mAge;
        private decimal mWeight;
        private decimal mHeight;
        private List<int> mStatsList;

        public string Name
        { 
            get { return mName; }
            set { mName = value; }
        }
        public string Race
        {
            get { return mRace; }
            set { mRace = value; }
        }
        public int Age
        {
            get { return mAge; }
            set { mAge = value; }
        }
        public decimal Weight
        {
            get { return mWeight; }
            set { mWeight = value; }
        }
        public decimal Height
        {
            get { return mHeight; }
            set { mHeight = value; }
        }
        public List<int> StatsList
        {
            get { return mStatsList; }
            set { mStatsList = value; }
        }
        
        public Character()
        {
            mName = string.Empty;
            mRace = string.Empty;
            mAge = 0;
            mWeight = 0;
            mHeight = 0;
            mStatsList = new List<int>();
            for (int count = 1; count <= 6; count++)
                mStatsList.Add(0);
        }

        public string FullName()
        {
            return Name + " the" + Race;
        }

        public string Character_Description()
        {
            return "Congratulations, " + Name + " the " + Race + " has appeared into the world. This individual is  " + Age.ToString() + " years old, weighting " + Weight.ToString() + "lbs, height of " + Height.ToString() + " inches and stats of: " + Environment.NewLine + "STR=" + mStatsList[0].ToString() + ",INT=" + mStatsList[1].ToString() + ",WIS=" + mStatsList[2].ToString() + ",DEX=" + mStatsList[3].ToString() + ",CON=" + mStatsList[4].ToString() + ",CHA=" + mStatsList[5].ToString();
        }

        public void ClearStats()
        {
            mStatsList.Clear();
        }

    }
}

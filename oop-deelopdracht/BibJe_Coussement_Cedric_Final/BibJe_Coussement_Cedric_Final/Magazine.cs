using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BibJe_Coussement_Cedric_Final
{
    internal class Magazine:ReadingRoomItem
    {
        public byte Month
        {
            get
            {
                return month;
            }

            set
            {
                if(value > 12)
                {
                    throw new ArgumentException($"De maand is maximaal 12.");
                }
                else
                {
                    month = value;
                }
            }
        }
        public uint Year { 
            get { return year; } 
            set { if (value > 2500) 
                {
                    throw new ArgumentException($"Het jaartal is maximaal 2500.");
                }
                else
                {
                    year = value;
                }
            }
        }
        private byte month;
        private uint year;

        public Magazine(string title, string publisher, byte month, uint year) : base(title, publisher)
        {
            this.Month = month;
            this.Year = year;
        }

        public override string Identification 
        {
            get
            {
                string cleanTitle = Title.Trim();
                string result = cleanTitle[0].ToString();

                for (int i = 1; i< cleanTitle.Length-1;i++)
                {
                    if (Title[i].ToString()==" ")
                    {
                        result = result + cleanTitle[i + 1];
                    }
                }
                result = result + Month+"" + Year;
                return result.ToUpper();


            } 
        }

        public override string Categorie { get { return "Maandblad"; } }

        
    }
}

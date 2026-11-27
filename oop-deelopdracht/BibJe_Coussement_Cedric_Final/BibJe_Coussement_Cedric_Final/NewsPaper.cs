using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibJe_Coussement_Cedric_Final
{
    internal class NewsPaper : ReadingRoomItem
    {
        public NewsPaper(string title, string publisher,DateTime date) : base(title, publisher)
        {
            this.Date = date;
        }
        public DateTime Date { get; set; }
        public override string Identification
        {
            get
            {
                string cleanTitle = Title.Trim();
                string result = cleanTitle[0].ToString();
                
                for (int i = 1; i < cleanTitle.Length - 1; i++)
                {
                    if (Title[i].ToString() == " ")
                    {
                       
                        result = result + cleanTitle[i + 1];
                        
                    }
                }
                result = result + Date.Month.ToString("00")  + Date.Year;
                return result.ToUpper();


            }
        }

        public override string Categorie { 
            get { return "Krant"; } }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibJe_Coussement_Cedric_Final
{
    internal abstract class ReadingRoomItem
    {
        public string Title { get; }
        public string Publisher { get; set; }
        public abstract string Identification { get; }
        public abstract string Categorie { get; }

        protected ReadingRoomItem(string title, string publisher)
        {
            if(title is null || title == "")
            {
                throw new EmptyValueException("Titel mag niet leeg zijn");
            }
            if (publisher is null || publisher == "")
            {
                throw new EmptyValueException("Uitgever mag niet leeg zijn");
            }
            this.Title = title;
            this.Publisher = publisher;
        }
    }
}

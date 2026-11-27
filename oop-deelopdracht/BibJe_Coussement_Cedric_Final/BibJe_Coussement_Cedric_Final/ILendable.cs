using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibJe_Coussement_Cedric_Final
{
  
        internal interface ILendable
        {
            bool IsAvailable { get; set; }
            DateTime BorrowingDate { get; set; }
            int BorrowDays { get; set; }
            void Borrow();
            void Return();
        }
    
}

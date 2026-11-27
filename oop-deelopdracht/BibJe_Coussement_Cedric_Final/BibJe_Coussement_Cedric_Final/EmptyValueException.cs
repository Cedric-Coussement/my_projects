using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibJe_Coussement_Cedric_Final
{
    internal class EmptyValueException:ApplicationException
    {
        public EmptyValueException(string message) : base(message) { 
        }
    }
}

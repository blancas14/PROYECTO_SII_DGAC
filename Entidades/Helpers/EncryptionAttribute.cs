using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class EncryptionAttribute : Attribute
    {
        public string Destination { get; set; }

        public EncryptionAttribute(string destination)
        {
            Destination = destination;
        }
    }
}

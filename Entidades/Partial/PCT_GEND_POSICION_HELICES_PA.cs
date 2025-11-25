using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_POSICION_HELICES_PA
    {
        public T_GEND_POSICION_HELICES_PA()
        {

        }

        [DataMember]
        public string XPOSICIONHELICESPA { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ENFERMEDAD_FICHA
    {
        public T_GEND_ENFERMEDAD_FICHA()
        {
            
        }

        [DataMember]
        public string XID_ENFERMEDAD_FICHA { get; set; }

        [DataMember]
        public string XID_FICHA_EXAMEN { get; set; }

        [DataMember]
        public string XID_ENFERMEDAD { get; set; }

        [DataMember]
        public string XID_ADVERBIO { get; set; }

    }
}

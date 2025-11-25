using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_GEND_ORI_PEL_IDR
    {
        public T_GEND_ORI_PEL_IDR() { }

        [DataMember]
        public string XID_ORI_PEL_IDR { get; set; }

        [DataMember]
        public string DESC_ESTADO_RBS { get; set; }

        [DataMember]
        public int ID_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public string COLOR { get; set; }
    }
}

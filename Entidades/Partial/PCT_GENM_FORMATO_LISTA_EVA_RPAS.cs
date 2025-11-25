using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_FORMATO_LISTA_EVA_RPAS
    {
        [DataMember]
        public string XID_FORMATO_LISTA { get; set; }
        [DataMember]
        public bool FLG_COPIA_FORMATO { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_COMPO_CORRECTIVA_NO
    {
        public T_GEND_COMPO_CORRECTIVA_NO()
        {
        }

        [DataMember]
        public string XID_COMPO_CORRECTIVA_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_COMPONENTE_PARTE_IDS { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }


        [DataMember]
        public string HORA_TSN_HORA { get; set; }

        [DataMember]
        public string HORA_TSO_HORA { get; set; }

        [DataMember]
        public string DESC_PARTE { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ACCION_CORRECTIVA_IDS
    {
        public T_GENM_ACCION_CORRECTIVA_IDS()
        {
        }
        [DataMember]
        public string XID_ACCION_CORRECTIVA_IDS { get; set; }

        [DataMember]
        public string XID_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_CARGO_IDS { get; set; }

        [DataMember]
        public string XID_SITUACION_IDS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string ITEM { get; set; }    

    }
}

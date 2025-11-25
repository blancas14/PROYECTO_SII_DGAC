using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CERTIF_REUNIONES
    {
        public T_GENM_CERTIF_REUNIONES()
        {}

        [DataMember]
        public string XID_CERTIF_REUNINES { get; set; }

        [DataMember]
        public string XID_PROCESO_CERTIFICACION { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XFECHA_DESIGNACION { get; set; }

        [DataMember]
        public bool FLG_RECEPCIONADO { get; set; }

        [DataMember]
        public string DESC_ESTADO_REUNION { get; set; }

        [DataMember]
        public string RNUM { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string DESC_ESTADO { get; set; }

    }
}

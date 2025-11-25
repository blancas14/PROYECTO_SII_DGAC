using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CONDICION_AERONAVE_NO
    {
        public T_GEND_CONDICION_AERONAVE_NO()
        { }

        [DataMember]
        public string XID_CONDICION_AERONAVE_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_CONDICION_IDS { get; set; }

        [DataMember]
        public string XID_SITUACION_IDS { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public string COND_AERONAVE { get; set; }

        [DataMember]
        public string EXP_SUCESO { get; set; }

        [DataMember]
        public string SUCESO_FABRICANTE { get; set; }

        [DataMember]
        public string COMPONENTE_FABRICANTE { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }
    }
}

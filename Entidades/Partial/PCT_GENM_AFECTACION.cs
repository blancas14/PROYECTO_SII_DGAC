using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_AFECTACION
    {
        public T_GENM_AFECTACION() { }

        [DataMember]
        public string XID_AFECTACION { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_PARTE_AERONAVE { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public string DESC_TRIPULACION { get; set; }

        [DataMember]
        public string DESC_CONSENCUENCIA { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }

    }
}

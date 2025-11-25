using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CATEGORIA_CAPACITACION
    {
        public T_GENM_CATEGORIA_CAPACITACION() { }

        [DataMember]
        public string XID_HCATEGORIA_CAPACITACION { get; set; }

        [DataMember]
        public string XID_CATEGORIA_CAPACITACION { get; set; }

        [DataMember]
        public string DESC_CATEGORIA { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public int ID_CATEGORIA_ORIGEN { get; set; }

        [DataMember]
        public string XID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public int ID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public string STR_FEC_CAPACITACION { get; set; }

        [DataMember]
        public string STR_FEC_VIGENCIA { get; set; }

        [DataMember]
        public string STR_FEC_ALERTA { get; set; }

        [DataMember]
        public string SEMAFORO { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

    }
}

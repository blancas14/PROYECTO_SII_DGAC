using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{

    public partial class T_GENM_CONTRATO_TRABAJADOR
    {
        public T_GENM_CONTRATO_TRABAJADOR() { }

        [DataMember]
        public string XID_CONTRATO_TRABAJADOR { get; set; }
        [DataMember]
        public string XID_HTRABAJADOR { get; set; }
        [DataMember]
        public string XID_TRABAJADOR { get; set; }
        [DataMember]
        public string XID_DIRECCION_MTC { get; set; }
        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }
        [DataMember]
        public string XID_TIPO_CONTRATO { get; set; }
        [DataMember]
        public string XID_CARGO_DGAC { get; set; }
        [DataMember]
        public string XID_ANO { get; set; }
        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }
        [DataMember]
        public string NUM_MESES { get; set; }
        [DataMember]
        public Decimal CANTIDAD { get; set; }

        [DataMember]
        public string DESC_DIRECCION_MTC { get; set; }
        [DataMember]
        public string DESC_COORDINACION { get; set; }
        [DataMember]
        public string DESC_TIPO_CONTRATO { get; set; }
        [DataMember]
        public string FECHA_INGRESO { get; set; }
        [DataMember]
        public string FECHA_TERMINO { get; set; }
    }
}

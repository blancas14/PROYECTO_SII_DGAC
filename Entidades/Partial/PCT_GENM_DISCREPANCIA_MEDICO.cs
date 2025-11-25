using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DISCREPANCIA_MEDICO
    {
        public T_GENM_DISCREPANCIA_MEDICO() { }

        [DataMember]
        public string XID_DISCREPANCIA_MEDICO { get; set; }

        [DataMember]
        public string XID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public string XESTADO_DISCREPANCIA_DS { get; set; }

        [DataMember]
        public bool FLG_FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string XDISCREP_CRI_COORDI_DS { get; set; }

        [DataMember]
        public string XTIPO_SUSTENTO { get; set; }

        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO_DISC { get; set; }

        [DataMember]
        public string DESCRIPCION_CRIPTICIDAD { get; set; }

        [DataMember]
        public string ACCION { get; set; }

        [DataMember]
        public int XVALIDA_LEVANTAMIENTO { get; set; }

        [DataMember]
        public int XVALIDA_VENCIMIENTO { get; set; }

        [DataMember]
        public int XVALIDA_DISCREPANCIA { get; set; }

        [DataMember]
        public int XVALIDA_ESTADO { get; set; }

        [DataMember]
        public string OBSERVACION_RESUMEN { get; set; }

        [DataMember]
        public string FLG_DISCREPANCIA { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string DESCRIPCION_COORDINACION { get; set; }

        [DataMember]
        public string NUM_ORDEN { get; set; }

        [DataMember]
        public string DESCRIPCION_NORMA { get; set; }

        [DataMember]
        public string VALOR_FECHA { get; set; }

    }
}

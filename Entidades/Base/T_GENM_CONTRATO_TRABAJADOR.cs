using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_CONTRATO_TRABAJADOR : BEPaginacion
    {
        [DataMember]
        public int ID_CONTRATO_TRABAJADOR { get; set; }
        [DataMember]
        public int ID_HTRABAJADOR { get; set; }
        [DataMember]
        public int ID_DIRECCION_MTC { get; set; }
        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }
        [DataMember]
        public int ID_TIPO_CONTRATO { get; set; }
        [DataMember]
        public int ID_CARGO_DGAC { get; set; }
        [DataMember]
        public int ID_ANO { get; set; }
        [DataMember]
        public int ID_MES { get; set; }
        [DataMember]
        public string DESC_FECHA_CONTRATO { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public bool FLG_VIGENTE { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public string FECHA_CESE { get; set; }
        [DataMember]
        public bool FLG_CESE_CONTRATO { get; set; }
        [DataMember]
        public string OBSERVACION_CESE { get; set; }

        [DataMember]
        public int CANT_DIAS_VACACION { get; set; }

    }
}

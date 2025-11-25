using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_REPORTE_RAI_AERONAVE_PA : BEPaginacion
    {
        [DataMember]
        public int ID_RAI_AERONAVE_PA { get; set; }

        [DataMember]
        public bool FLG_OPCION_MATRICULA { get; set; }

        [DataMember]
        public int ID_REPORTE_RAI { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int CONTREGISTRO { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_AREA_RESTRICTIVA_RAI { get; set; }

        [DataMember]
        public int ID_FASE_VUELO_RAI { get; set; }

        [DataMember]
        public int ID_PRECATEGORIZACION_RAI { get; set; }

        [DataMember]
        public int ID_TIPO_OCURRENCIA_RAI { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USURIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_EVALUACION_COMLING_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public int ID_EXAMEN_COMLING_PVE { get; set; }

        [DataMember]
        public int ID_USUARIO_PVE { get; set; }

        [DataMember]
        public int ID_RESERVA_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_VERSION_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string COD_EVALUACION_COMLING { get; set; }

        [DataMember]
        public DateTime FECHA_EVALUACION { get; set; }

        [DataMember]
        public DateTime FECHA_HORA_INICIAL { get; set; }

        [DataMember]
        public DateTime FECHA_HORA_FINAL { get; set; }

        [DataMember]
        public string NOMBRE_PC { get; set; }

        [DataMember]
        public bool FLG_REVISADO { get; set; }

        [DataMember]
        public string PRONUNCIACION { get; set; }

        [DataMember]
        public string ESTRUCTURA { get; set; }

        [DataMember]
        public string VOCABULARIO { get; set; }

        [DataMember]
        public string FLUIDEZ { get; set; }

        [DataMember]
        public string COMPRENSION { get; set; }

        [DataMember]
        public string INTERACCIONES { get; set; }

        [DataMember]
        public string RESULTADO_FINAL { get; set; }

        [DataMember]
        public string URL_FOTOGRAFIA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
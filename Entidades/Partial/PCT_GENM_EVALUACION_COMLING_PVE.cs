using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVALUACION_COMLING_PVE
    {
        [DataMember]
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public string XID_EXAMEN_COMLING_PVE { get; set; }

        [DataMember]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        public string XID_RESERVA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_VERSION_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_EXAMEN_COMLING_PVE { get; set; }

        [DataMember]
        public string DESC_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_EVALUADOR { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION_DESDE { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION_HASTA { get; set; }

        [DataMember]
        public string HORA_INICIAL { get; set; }

        [DataMember]
        public string HORA_FINAL { get; set; }

        [DataMember]
        public int ID_LENGUAJE_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_LENGUAJE_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_VERSION_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }
        [DataMember]
        public int NRO_CALIFICADOR { get; set; }

        [DataMember]
        public string CONFOR_CALIFI_LINGUISTICO { get; set; }

        [DataMember]
        public string CONFOR_CALIFI_OPERACIONAL { get; set; }

    }
}
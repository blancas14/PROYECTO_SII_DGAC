using System;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_CALIBRACION_TEST_PVE
    {
        [DataMember]
        public string XID_CALIBRACION_TEST_PVE { get; set; }

        [DataMember]
        public string XID_EXAMEN_CALIBRACION_PVE { get; set; }

        [DataMember]
        public string XID_EVALUADOR_PVE { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public string XFECHA_HORA_INICIAL { get; set; }

        [DataMember]
        public string XFECHA_HORA_FINAL { get; set; }

        [DataMember]
        public string TITULO { get; set; }

        [DataMember]
        public string CONTENIDO { get; set; }

        [DataMember]
        public int NRO_TOTAL_PREGUNTA { get; set; }

        [DataMember]
        public int NRO_MAX_INTENTO { get; set; }

        [DataMember]
        public int NOTA_APROBATORIA { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_VERSION_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_RATING_FORM_PVE { get; set; }

        [DataMember]
        public bool FLG_BLOQUEADO { get; set; }


        [DataMember]
        public string NOMBRES_APELLIDOS { get; set; }

        [DataMember]
        public string TIPO_EVALUADOR { get; set; }

        [DataMember]
        public string PORCENTAJE_OBTENIDO { get; set; }

        [DataMember]
        public string SITUACION_TEST { get; set; }

        [DataMember]
        public int NRO_INTENTO { get; set; }

    }
}

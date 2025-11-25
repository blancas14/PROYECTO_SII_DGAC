using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_CALIBRACION_TEST_PVE
    {
        [DataMember]
        public int ID_CALIBRACION_TEST_PVE { get; set; }

        [DataMember]
        public int ID_EXAMEN_CALIBRACION_PVE { get; set; }

        [DataMember]
        public int ID_EVALUADOR_PVE { get; set; }

        [DataMember]
        public int ID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public DateTime FECHA_HORA_INICIAL { get; set; }

        [DataMember]
        public DateTime FECHA_HORA_FINAL { get; set; }

        [DataMember]
        public int PUNTAJE_MAXIMO { get; set; }

        [DataMember]
        public int PUNTAJE_FINAL { get; set; }

        [DataMember]
        public bool FLG_APROBADO { get; set; }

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

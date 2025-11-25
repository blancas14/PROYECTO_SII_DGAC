using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_EXAMEN_TEORICO_RPAS_PVE: BEPaginacion
    {
        [DataMember]
        public int ID_EXAMEN_TEORICO_RPAS_PVE { get; set; }

        [DataMember]
        public int ID_CATEGORIA_RPAS_PVE { get; set; }

        [DataMember]
        public int ID_USUARIO_PVE { get; set; }

        [DataMember]
        public int ID_RESERVA_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string DIRECCION_IP { get; set; }

        [DataMember]
        public string COD_EXAMEN_TEORICO_RPAS { get; set; }

        [DataMember]
        public DateTime FECHA_EVALUACION { get; set; }

        [DataMember]
        public DateTime FECHA_HORA_INICIAL { get; set; }

        [DataMember]
        public DateTime FECHA_HORA_FINAL { get; set; }

        [DataMember]
        public DateTime FECHA_FIN_PROGRAMADO { get; set; }

        [DataMember]
        public int NRO_RPTA_CORRECTA { get; set; }

        [DataMember]
        public int NRO_RPTA_ERRONEA { get; set; }

        [DataMember]
        public int NRO_PREG_SIN_CONTESTAR { get; set; }

        [DataMember]
        public int PUNTAJE_FINAL { get; set; }

        [DataMember]
        public string URL_REPORTE_RESULTADO { get; set; }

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

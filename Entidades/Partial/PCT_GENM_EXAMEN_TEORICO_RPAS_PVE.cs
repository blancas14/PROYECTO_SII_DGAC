using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_EXAMEN_TEORICO_RPAS_PVE
    {
        [DataMember]
        public string XID_EXAMEN_TEORICO_RPAS_PVE { get; set; }

        [DataMember]
        public string XID_CATEGORIA_RPAS_PVE { get; set; }

        [DataMember]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        public string XID_RESERVA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string HORA_INICIAL { get; set; }

        [DataMember]
        public string HORA_FINAL { get; set; }

        [DataMember]
        public string XFECHA_FIN_PROGRAMADO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string COD_CATEGORIA_RPAS { get; set; }

        [DataMember]
        public string DESC_CATEGORIA_RPAS_PVE { get; set; }

        [DataMember]
        public string DESC_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        public bool FLG_BLOQUEADO { get; set; }
    }
}

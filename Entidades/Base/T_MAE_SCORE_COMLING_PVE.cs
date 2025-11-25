using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_SCORE_COMLING_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_SCORE_COMLING_PVE { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int RANGO_MIN { get; set; }

        [DataMember]
        public int RANGO_MAX { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Color fondo es obligatorio.")]
        public string COLOR_FONDO { get; set; }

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

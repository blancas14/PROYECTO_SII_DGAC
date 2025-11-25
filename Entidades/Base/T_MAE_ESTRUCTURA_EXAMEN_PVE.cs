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
    public partial class T_MAE_ESTRUCTURA_EXAMEN_PVE: BEPaginacion
    {
        [DataMember]
        public int ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(150, ErrorMessage = "El campo Descripción no puede superar los 150 caracteres.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [MaxLength(4000, ErrorMessage = "El campo Enunciado no puede superar los 4000 caracteres.")]
        public string ENUNCIADO { get; set; }

        [DataMember]
        public string URL_MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public string URL_AUDIO_ENUNCIADO { get; set; }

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

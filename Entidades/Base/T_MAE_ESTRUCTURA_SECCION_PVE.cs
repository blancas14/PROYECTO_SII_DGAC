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
    public partial class T_MAE_ESTRUCTURA_SECCION_PVE : BESortable
    {
        [DataMember]
        public int ID_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        public int ID_ESTRUCTURA_PARTE_PVE { get; set; }

        [DataMember]
        public int NRO_SECCION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(150, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '150'.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [MaxLength(4000, ErrorMessage = "El campo Enunciado debe ser un tipo de cadena o matriz con una longitud máxima de '4000'.")]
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

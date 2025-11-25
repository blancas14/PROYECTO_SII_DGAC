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
    public partial class T_MAE_ESTRUCTURA_PREGUNTA_PVE : BESortable
    {
        [DataMember]
        public int ID_ESTRUCTURA_PREGUNTA_PVE { get; set; }

        [DataMember]
        public int ID_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Formato de Pregunta es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Formato de Pregunta es obligatorio.")] 
        public int ID_FORMATO_PREGUNTA_PVE { get; set; }

        [DataMember]
        public int NRO_PREGUNTA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(150, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '150'.")]
        public string DESCRIPCION { get; set; }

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

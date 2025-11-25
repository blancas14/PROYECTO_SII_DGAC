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
    public partial class T_MAE_ROL_PREGUNTA_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_ROL_PREGUNTA_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Código es obligatorio.")]
        [MaxLength(10, ErrorMessage = "El campo Código debe ser un tipo de cadena o matriz con una longitud máxima de '10'.")]
        public string COD_ROL_PREGUNTA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(150, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '150'.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string URL_IMAGEN { get; set; }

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

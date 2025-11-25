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
    public partial class T_MAE_TEMA_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_TEMA_PVE { get; set; }

        [DataMember]
        public string COD_TEMA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo descripción es obligatorio.")]
        [MaxLength(300, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '300'.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [MaxLength(500, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '500'.")]
        public string ANOTACION { get; set; }

        [DataMember]
        public int NRO_PREGUNTA_TEMA { get; set; }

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

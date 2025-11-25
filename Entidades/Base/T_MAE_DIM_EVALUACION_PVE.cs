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
    public partial class T_MAE_DIM_EVALUACION_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public int NRO_DIMENSION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '100'.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Color de Fondo es obligatorio.")]
        [MaxLength(7, ErrorMessage = "El campo Color de Fondo no debe contener más de 7 caracteres.")]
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

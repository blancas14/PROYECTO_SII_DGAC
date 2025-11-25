using Entidades.Helpers;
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
    public partial class T_GEND_OPCION_CRITERIO_EVAL
    {
        [DataMember]
        public int ID_OPCION_CRITERIO_EVAL { get; set; }

        [DataMember]
        public int ID_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public int NRO_OPCION_CRITERIO { get; set; }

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

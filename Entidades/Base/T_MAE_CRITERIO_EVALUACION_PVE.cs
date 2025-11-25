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
    public partial class T_MAE_CRITERIO_EVALUACION_PVE : BESortable
    {
        [DataMember]
        public int ID_CRITERIO_EVALUACION_PVE { get; set; }

        [DataMember]
        public int ID_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public int ID_CONTROL_FORMULARIO_PVE { get; set; }

        [DataMember]
        public int NRO_CRITERIO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Nombre no debe contener más de 100 caracteres.")]
        public string NOMBRE_CRITERIO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Descripción no debe contener más de 100 caracteres.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public bool FLG_COMENTARIO { get; set; }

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

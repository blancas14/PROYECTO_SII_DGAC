using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EXAMEN_TEORICO_PVE
    {
        [DataMember]
        public string XID_EXAMEN_TEORICO_PVE { get; set; }

        [DataMember]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Categoría es obligatorio.")]
        public string XID_CATEGORIA_PVE { get; set; }

        [DataMember]
        public string XID_ESTADO_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Administrado es obligatorio.")]
        public string XID_PERSONA_NATURAL_PVE { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION_DESDE { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION_HASTA { get; set; }

        [DataMember]
        [MaxLength(10, ErrorMessage = "El campo Fecha Evaluación debe ser un tipo de cadena o matriz con una longitud máxima de '10'.")]
        [RegularExpression("(((0|1)[0-9]|2[0-9]|3[0-1])\\/(0[1-9]|1[0-2])\\/((19|20)\\d\\d))$", ErrorMessage = "El campo Fecha Evaluación no es una fecha válida.")]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_EVALUADOR { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string COD_CATEGORIA { get; set; }

        [DataMember]
        public string DESC_CATEGORIA { get; set; }

        [DataMember]
        public string DESC_ESTADO_EXAMEN { get; set; }

        [DataMember]
        public bool FLG_PROGRAMADO { get; set; }

        [DataMember]
        public bool FLG_BLOQUEADO { get; set; }

        [DataMember]
        public int NOTA_APROBATORIA { get; set; }

        [DataMember]
        public bool FLG_APROBADO { get; set; }
    }
}

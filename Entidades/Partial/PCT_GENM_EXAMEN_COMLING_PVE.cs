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
    public partial class T_GENM_EXAMEN_COMLING_PVE
    {
        [DataMember]
        public string XID_EXAMEN_COMLING_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Estructura es obligatorio.")]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_LENGUAJE_EXAMEN { get; set; }

        [DataMember]
        public string DESC_ESTRUCTURA_EXAMEN { get; set; }

        [DataMember]
        [EnsureOneElement(ErrorMessage = "El campo Tipo de Licencia es obligatorio.")]
        public string[] XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public List<T_GEND_EXAMEN_TIPO_LICENCIA> Lista_Gend_Examen_Tipo_Licencia { get; set; }
    }
}

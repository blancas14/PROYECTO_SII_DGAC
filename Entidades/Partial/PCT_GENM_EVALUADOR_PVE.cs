using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVALUADOR_PVE
    {
        [DataMember]
        public string XID_EVALUADOR_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "The Rater field is required.")]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_TIPO_EVALUADOR_PVE { get; set; }

        [DataMember]
        public bool FLG_BLOQUEADO { get; set; }
    }
}

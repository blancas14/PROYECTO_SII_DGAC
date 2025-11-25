using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_INSPECTOR_RESOLUCION
    {
        [DataMember]
        public string XID_INSPECTOR_RESOLUCION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Año es obligatorio.")]
        public string XID_ANO { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }
    }
}

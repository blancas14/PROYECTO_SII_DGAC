using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_DIGITAL_JIAC
    {
        public T_GEND_ARCHIVO_DIGITAL_JIAC()
        { }

        [DataMember]
        public string XID_ARCHIVO_DIGITAL_JIAC { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe seleccionar el Tipo Archivo")]
        [Display(Name = "Tipo Archivo")]
        public string XID_TIPO_ARCHIVO_JIAC { get; set; }

        [DataMember]
        public string XID_INFRACCION { get; set; }

        [DataMember]
        public string DESC_ARCHIVO_JIAC { get; set; }

    }
}

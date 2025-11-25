using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_HCAPACITACION_PERSONAL
    {
        public T_GENM_HCAPACITACION_PERSONAL() { }

        [DataMember]
        public string XID_HCAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public string XID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string XID_HTRABAJADOR { get; set; }

        [DataMember]
        public string XID_CAPACITACION_ORIGEN { get; set; }

        [DataMember]
        [Display(Name="Usuario responsable:")]
        public string USUARIO { get; set; }

        [DataMember]
        [Display(Name = "Nombre Completo:")]
        public string FULL_NAME { get; set; }

        [DataMember]
        [Display(Name = "Fecha:")]
        public string FECHA_CATEGORIZACION { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESPONSABLE_COORDI_TEC
    {
        public T_GENM_RESPONSABLE_COORDI_TEC() { }
        [DataMember]
        public string XID_RESPONSABLE_COORDI_TEC { get; set; }
        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }
        [DataMember]
        public string XID_HTRABAJADOR { get; set; }

        [DataMember]
        [Required(ErrorMessage="Debe seleccionar un trabajador")]
        public string XID_TRABAJADOR { get; set; }
        [DataMember]
        public string FULL_NAME_TRABAJADOR { get; set; }

        [DataMember]
        public string CONDICION_JEFATURA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe seleccionar la situacion del trabajador")]
        public string XSITUACION { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public string XID_USUARIO { get; set; }
    }
}

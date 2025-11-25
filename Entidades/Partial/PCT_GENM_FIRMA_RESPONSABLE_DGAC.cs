using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_GENM_FIRMA_RESPONSABLE_DGAC
    {
        public T_GENM_FIRMA_RESPONSABLE_DGAC(){}
        [DataMember]
        public string XID_FIRMA_RESPONSABLE_DGAC { get; set; }
        [DataMember]
        public string XID_UNIDAD_ORGANICA { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
        [DataMember]
        [Required]
        public string XID_USUARIO { get; set; }
        [DataMember]
        [Display(Name = "Cargo")]
        [Required]
        public string XCARGO { get; set; }  
        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }
        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }
        [DataMember]
        [Display(Name = "Jefe del Area")]
        [Required]
        public string FULL_NAME_PERSONA_NATURAL { get; set; }
    }
}

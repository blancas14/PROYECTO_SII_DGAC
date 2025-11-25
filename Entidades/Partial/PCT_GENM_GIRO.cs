using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_GIRO
    {
        public T_GENM_GIRO() { }

        [DataMember]
        public int ID_COORDINACIONTEC_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Coordinación Tecnica")]
        [Required]
        public List<int> ID_COORDINACION_TECNICAS { get; set; }
        
        [DataMember]
        [Display(Name = "Giro")]
        public string XGIRO { get; set; }

        public List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICAS { get; set; }
        public List<T_GENM_HABILITACION> l_T_Genm_Habilitacion { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }
        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string XUSUARIO { get; set; }
    }
}

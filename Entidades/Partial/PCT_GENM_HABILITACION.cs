using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_HABILITACION
    {
        public T_GENM_HABILITACION() { }

        [DataMember]
        public string GIRO { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_GENM_GIROS { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICAS { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Coordinacion Tecnica")]
        public List<int> ID_COORDINACION_TECNICAS { get; set; }

        [DataMember]
        public string XHABILITACION { get; set; }

        [DataMember]
        public int ID_CERTIFICACION { get; set; }

        [DataMember]
        public string TIPO_HABILITACION { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }


        
    }
}

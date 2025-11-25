using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVALUACION_PER
    {
        public T_GENM_EVALUACION_PER() { }

        [DataMember]
        public string XID_EVALUACION_PER { get; set; }

        [DataMember]
        public string XID_PERSONA_SUPERVISADA { get; set; }

        [DataMember]
        public string XID_SUPERVISOR { get; set; }

        [DataMember]
        public List<T_GENM_TRABAJADOR> l_T_GENM_TRABAJADOR { get; set; }

        [DataMember]
        public List<T_GENM_DIRECCION_MTC> l_T_GENM_DIRECCION_MTC { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> l_T_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> l_T_GENM_PERSONA_NATURAL { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> l_T_GENM_PERSONA_SUPERVISADA { get; set; }

        [DataMember]
        public List<T_GENM_ORGANIGRAMA_PER> l_T_GENM_ORGANIGRAMA_PER { get; set; }

        [DataMember]
        [Display(Name = "Fecha")]
        public string XFECHA_RESULTADO { get; set; }

        [DataMember]
        [Display(Name = "Fecha")]
        public string XID_DEPENDENCIA { get; set; }

        [DataMember]
        public string DESC_DIRECCION { get; set; }

        [DataMember]
        public string DESC_COORDINACION { get; set; }

        [DataMember]
        public string NOMBRE_SUPERVISOR { get; set; }

        [DataMember]
        public bool FLG_DEPENDENCIA { get; set; }

        [DataMember]
        public bool FLG_VISTA { get; set; }

        [DataMember]
        public bool FLG_REGISTRO { get; set; }
    }
}

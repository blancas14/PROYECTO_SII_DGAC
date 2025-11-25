using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Entidades
{
    public partial class T_GEND_PV_DATOS_OPERADOR
    {
        public T_GEND_PV_DATOS_OPERADOR() 
        {
            L_GENM_PAIS = new List<T_GENM_PAIS>();
            L_GENM_PV_USUARIO_PREVALID = new List<T_GENM_USUARIO>();
        }
        [DataMember]
        public string XID_PV_DATOS_OPERADOR { get; set; }
        [DataMember]
        public string XID_SOL_PERMIS_INTERNACI_PV { get; set; }     
        [DataMember]
        [Display(Name = "País")]
        public string XID_PAIS { get; set; }       
        [DataMember]
        [Display(Name = "País")]
        public string PAIS { get; set; }
        [DataMember]
        [Display(Name = "Usuario SIIDGAC")]
        public string XID_PV_USUARIO_PREVALID { get; set; }
        [DataMember]
        [Display(Name = "País")]
        public List<T_GENM_PAIS> L_GENM_PAIS { get; set; }
        [DataMember]
        [Display(Name = "Usuario SIIDGAC")]
        public List<T_GENM_USUARIO> L_GENM_PV_USUARIO_PREVALID { get; set; }
    }
}
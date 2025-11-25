using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GENM_HELIPUERTO
    {
        public T_GENM_HELIPUERTO() { }

        [DataMember]
        [Display(Name = "Helipuerto:")]
        public string XHELIPUERTO { get; set; }
        [DataMember]
        public string XHELIPUERTO_FIN { get; set; }
        [DataMember]
        [Display(Name = "País")]
        public string XPAIS { get; set; }
        [DataMember]
        [Display(Name = "Ciudad")]
        public string XCIUDAD { get; set; }
        [DataMember]
        [Display(Name = "Departamento")]
        public string XDEPARTAMENTO { get; set; }
        [DataMember]
        [Display(Name = "Provincia")]
        public string XPROVINCIA { get; set; }
        [DataMember]
        [Display(Name = "Distrito")]
        public string XDISTRITO { get; set; }
        [DataMember]
        public string XDESCRIPCION_PAIS { get; set; }
        [DataMember]
        public string XDESCRIPCION_DEPARTAMENTO { get; set; }
        [DataMember]
        public string XDESCRIPCION_PROVINCIA { get; set; }
        [DataMember]
        public string XDESCRIPCION_DISTRITO { get; set; }
    }
}

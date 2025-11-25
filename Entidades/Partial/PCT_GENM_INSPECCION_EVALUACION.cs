using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECCION_EVALUACION
    {
        public T_GENM_INSPECCION_EVALUACION() { }

        [DataMember]
        public string XID_INSPECCION_EVALUACION { get; set; }

        [DataMember]
        public string XID_PROGRAMACION_EVALUACION { get; set; }

        [DataMember]
        public string XID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        [Display(Name = "Matricula")]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Lugar Inicio")]
        public int ID_AERODROMO_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Lugar Fin")]
        public int ID_AERODROMO_FIN { get; set; }

        [DataMember]
        [Display(Name = "Lugar Inicio")]
        public int ID_HELIPUERTO_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Lugar Fin")]
        public int ID_HELIPUERTO_FIN { get; set; }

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
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XMATRICULA { get; set; }

        [DataMember]
        public string XFECHA_INSPECCION { get; set; }

        [DataMember]
        public string LUGAR_INICIO { get; set; }

        [DataMember]
        public string LUGAR_FIN { get; set; }

        [DataMember]
        public string DESC_DEPARTAMENTO { get; set; }

        [DataMember]
        public string DESC_PROVINCIA { get; set; }

        [DataMember]
        public string DESC_DISTRITO { get; set; }
        
        
    }
}

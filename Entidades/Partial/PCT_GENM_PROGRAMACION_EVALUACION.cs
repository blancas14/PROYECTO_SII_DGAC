using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PROGRAMACION_EVALUACION
    {
        public T_GENM_PROGRAMACION_EVALUACION() { }

        [DataMember]
        public string XID_PROGRAMACION_EVALUACION { get; set; }

        [DataMember]
        public string XID_EVAL_PRACTICA_ONLINE { get; set; }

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
        [Display(Name = "Fecha Inicio")]
        [Required]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Fin")]
        [Required]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESCRIPCION_GIRO { get; set; }

        [DataMember]
        public string DESC_TIPO_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Inspector Evaluador")]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "Personal Aeronáutico")]
        public string NOMBRE_SOLICITANTE { get; set; }

        [DataMember]
        public string DESC_LUGAR { get; set; }

        [DataMember]
        public string DESC_DEPARTAMENTO{ get; set; }

        [DataMember]
        public string DESC_PROVINCIA { get; set; }

        [DataMember]
        public string DESC_DISTRITO { get; set; }


    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_INSPECTOR : BEPaginacion
    {
        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "Coordinacion Técnica")]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_TRABAJADOR { get; set; }

        [DataMember]
        [Display(Name = "Resolución Directorial")]
        public string RESOLUCION_DIRECTORIAL { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}

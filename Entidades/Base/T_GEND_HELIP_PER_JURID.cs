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
    public partial class T_GEND_HELIP_PER_JURID : BEPaginacion
    {
        [DataMember]
        public int ID_HELIP_PER_JURID { get; set; }

        [DataMember]
        public int ID_HELIPUERTO { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inicio")]
        public DateTime FECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Fin")]
        public DateTime FECHA_FIN { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        [Display(Name = "Propietario")]
        public bool FLG_PROPIETARIO { get; set; }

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

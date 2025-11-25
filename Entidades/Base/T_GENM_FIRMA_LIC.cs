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
    public partial class T_GENM_FIRMA_LIC : BEPaginacion
    {
        [DataMember]
        public int ID_FIRMA_LIC { get; set; }

        [DataMember]
        [Display(Name = "Datos del Responsable")]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        [Display(Name = "Cargo")]
        public int ID_CARGO { get; set; }

        [DataMember]
        [Display(Name = "Actualizar Firma")]
        public string URL_FIRMA { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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

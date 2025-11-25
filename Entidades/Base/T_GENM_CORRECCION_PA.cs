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
    public partial class T_GENM_CORRECCION_PA
    {
        [DataMember]
        public int ID_CORRECCION_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_DIV_CORRECCION_PA { get; set; }

        [DataMember]
        [Display(Name = "Mensaje")]
        [Required(ErrorMessage = "Debe ingresar un mensaje")]
        public string MENSAJE { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool CORREGIDO { get; set; }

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

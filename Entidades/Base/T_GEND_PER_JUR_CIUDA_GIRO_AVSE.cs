using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PER_JUR_CIUDA_GIRO_AVSE
    {
        public int ID_PER_JUR_CIUDA_GIRO_AVSE { get; set; }        
        public int ID_USUARIO_REG { get; set; }
        public DateTime FEC_REG { get; set; }
        public int ID_USUARIO_ACT { get; set; }
        public DateTime FEC_ACT { get; set; }
        public int ID_PERSONA_JURIDICA { get; set; }
        public int ID_GIRO { get; set; }
        public int ID_CIUDAD { get; set; }
        public int ID_HABILITACION { get; set; }
        public int ID_AERODROMO { get; set; }
        public int ID_HELIPUERTO { get; set; }
        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }
    }
}

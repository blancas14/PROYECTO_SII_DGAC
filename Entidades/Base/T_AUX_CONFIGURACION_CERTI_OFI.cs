using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Entidades
{
    public partial class T_AUX_CONFIGURACION_CERTI_OFI : BEPaginacion
    {
        [DataMember]
        public int ID_CONFIGURACION_CERTI_OFI { get; set; }
        [DataMember]
        [MaxLength(250)]
        public string NOMBRE { get; set; }
        [DataMember]
        [MaxLength(4000)]
        [Required(ErrorMessage = "El campo DESCRIPCIÓN es obligatorio.")]
        public string DESCRIPCION { get; set; }
        [DataMember]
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

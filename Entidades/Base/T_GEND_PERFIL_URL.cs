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
    public partial class T_GEND_PERFIL_URL : BEPaginacion
    {
        [DataMember]
        public int ID_PERFIL_URL { get; set; }
        [DataMember]
        public int ID_PERFIL { get; set; }
        [DataMember]
        [Display(Name = "Url")]
        [Required]
        public string DESCRIPCION { get; set; }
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

        public string XPERFIL { get; set; }

        public string XID_PERFIL_URL { get; set; }
    }
}

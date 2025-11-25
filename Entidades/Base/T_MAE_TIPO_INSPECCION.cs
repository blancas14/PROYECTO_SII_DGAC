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
    public partial class T_MAE_TIPO_INSPECCION : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        
        [DataMember]
        public DateTime FEC_REG { get; set; }
        
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }   

        [DataMember]
        [Required]
        [Display(Name = "Color")]
        public string COLOR { get; set; }
    }
}

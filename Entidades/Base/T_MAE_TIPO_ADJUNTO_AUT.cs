using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_MAE_TIPO_ADJUNTO_AUT : BEPaginacion
    {
        [DataMember]
        public int? ID_TIPO_ADJUNTO_AUT { get; set; }
        [DataMember]
        [Display(Name="Descripción Español")]
        [Required(ErrorMessage="Debe Ingresar la descripcion en español")]
        public string DESC_ADJUNTO_ESP { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Debe Ingresar la descripcion en ingles")]
        [Display(Name = "Descripción Ingles")]
        public string DESC_ADJUNTO_ENG { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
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

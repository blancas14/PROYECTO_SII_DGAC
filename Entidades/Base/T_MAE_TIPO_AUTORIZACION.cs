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
    public partial class T_MAE_TIPO_AUTORIZACION : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_AUTORIZACION { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Tipo Autorización Origen")]
        public string ID_AUTORIZACION_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Es un Tipo Autorizacion Activo?")]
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

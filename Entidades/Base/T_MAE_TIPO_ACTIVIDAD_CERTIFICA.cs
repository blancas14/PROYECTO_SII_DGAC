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
    public partial class T_MAE_TIPO_ACTIVIDAD_CERTIFICA : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_ACTIVIDAD_CERTIFICA { get; set; }
        [DataMember]
        [Display(Name = "Descripción :")]
        public string DESC_TIPO_ACTIVIDAD { get; set; }
        [DataMember]
        [Display(Name="Activo ?")]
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

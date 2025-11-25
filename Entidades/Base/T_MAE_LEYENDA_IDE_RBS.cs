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
    public partial class T_MAE_LEYENDA_IDE_RBS
    {
        [DataMember]
        public int ID_LEYENDA_IDE_RBS { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string DESC_VALOR_IDE { get; set; }

        [DataMember]
        public int VALOR_IDE_I { get; set; }

        [DataMember]
        public int VALOR_IDE_F { get; set; }

        [DataMember]
        public string DESC_IDE { get; set; }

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

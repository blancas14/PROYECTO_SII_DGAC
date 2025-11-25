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
    public partial class T_GEND_DET_TITULO_NO
    {
        [DataMember]
        public int ID_DET_TITULO_NO { get; set; }

        [DataMember]
        public int ID_TITULO_SUCESO_NO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        [Display(Name = "Estado")]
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

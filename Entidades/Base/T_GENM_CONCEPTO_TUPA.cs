using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class T_GENM_CONCEPTO_TUPA
    {
        [DataMember]
        public int ID_CONCEPTO_TUPA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string CODIGO_TUPA { get; set; }

        [DataMember]
        public string  CODIGO_TRIBUTO { get; set; }

        [DataMember]
        public decimal UIT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int  ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

    }
}

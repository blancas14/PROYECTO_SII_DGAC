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
    public partial class T_MAE_FORMATO_PER
    {
        [DataMember]
        public int ID_FORMATO_PER { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string NOMBRE_FACTOR { get; set; }

        [DataMember]
        public int ID_FORMATO_ORIGEN { get; set; }

        [DataMember]
        public int ID_TIPO_FORMATO { get; set; }

        [DataMember]
        public int NUMERO { get; set; }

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

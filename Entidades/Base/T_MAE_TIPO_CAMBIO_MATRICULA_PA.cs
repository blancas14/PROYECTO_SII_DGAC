using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_TIPO_CAMBIO_MATRICULA_PA
    {
        [DataMember]
        public int ID_TIPO_CAMBIO_MATRICULA_PA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int  ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }
    }
}

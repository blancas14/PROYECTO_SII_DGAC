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
    public partial class T_MAE_ACCESO_LISTA_IDE
    {
        [DataMember]
        public int ID_ACCESO_LISTA_IDE { get; set; }
        [DataMember]
        public int ID_LISTA_VERIFICACION_DSA { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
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

        [DataMember]
        public int ID_INS_EMPRESA_IDE { get; set; }
    }
}

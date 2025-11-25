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
    public partial class T_MAE_LIBRO_RBS
    {
        [DataMember]
        public int ID_LIBRO_RBS { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string TITULO { get; set; }

        [DataMember]
        public string URL_BOTON_01 { get; set; }

        [DataMember]
        public string URL_BOTON_02 { get; set; }

        [DataMember]
        public string DESC_BOTON_01 { get; set; }

        [DataMember]
        public string DESC_BOTON_02 { get; set; }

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

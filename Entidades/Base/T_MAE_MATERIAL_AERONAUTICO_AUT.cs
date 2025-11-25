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
    public partial class T_MAE_MATERIAL_AERONAUTICO_AUT
    {
        [DataMember]
        public int ID_MATERIAL_AERONAUTICO { get; set; }
        [DataMember]
        public string MATRICULA { get; set; }
        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }
        [DataMember]
        public int ID_MODELO_PA { get; set; }
        [DataMember]
        public string PESO_VACIO { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public string CALL_SIGN { get; set; }
        [DataMember]
        public string TCAS { get; set; }
        [DataMember]
        public string NIVEL_RUIDO_3 { get; set; }


    }
}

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
    public partial class T_MAE_GRADO_VALOR_PER
    {
        [DataMember]
        public int ID_GRADO_VALOR_PER { get; set; }

        [DataMember]
        public string NIVEL_VALORATIVO { get; set; }

        [DataMember]
        public int ID_TIPO_GRADO { get; set; }

        [DataMember]
        public int PUNTAJE_MINIMO { get; set; }

        [DataMember]
        public int PUNTAJE_MAXIMO { get; set; }
    }
}

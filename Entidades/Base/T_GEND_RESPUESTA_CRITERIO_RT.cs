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
    public partial class T_GEND_RESPUESTA_CRITERIO_RT
    {
        [DataMember]
        public int ID_RESPUESTA_CRITERIO { get; set; }
        [DataMember]
        public string ID_DIM_RATING_FORM { get; set; }
        [DataMember]
        public int ID_CRITERIO_RATING_FORM { get; set; }
        [DataMember]
        public string TIPO_CONTROL { get; set; }
        [DataMember]
        public string VALOR_RESPUESTA { get; set; }
        [DataMember]
        public string COMENTARIO { get; set; }

    }
}

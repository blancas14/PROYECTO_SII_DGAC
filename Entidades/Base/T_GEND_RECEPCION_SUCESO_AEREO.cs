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
    public partial class T_GEND_RECEPCION_SUCESO_AEREO : BEPaginacion
    {
        [DataMember]
        public int ID_RECEPCION_SUCESO_AEREO { get; set; }

        [DataMember]
        public int ID_SUCESO_AEREO { get; set; }

        [DataMember]
        public int ID_CARGO_OPERADOR { get; set; }

        [DataMember]
        public string NOMBRE { get; set; }

        [DataMember]
        public string FECHA { get; set; }

        [DataMember]
        public string EMAIL { get; set; }

        [DataMember]
        public string TELEFONO { get; set; }
    }
}

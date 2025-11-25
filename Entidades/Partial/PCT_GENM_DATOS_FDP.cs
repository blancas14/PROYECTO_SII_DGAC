using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_FDP
    {
        public T_GENM_DATOS_FDP() { }

        [DataMember]
        public string XID_FDP { get; set; }

        [DataMember]
        public string NOMBRE { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string FLG_CONFORME { get; set; }

        [DataMember]
        public string VUELO { get; set; }

        [DataMember]
        public string ORIGEN { get; set; }

        [DataMember]
        public string DESTINO { get; set; }

        [DataMember]
        public string FECHA_TRANSFER { get; set; }

        [DataMember]
        public int HORA_TRANSFER { get; set; }
    }
}

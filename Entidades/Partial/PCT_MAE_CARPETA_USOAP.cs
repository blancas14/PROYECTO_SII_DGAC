using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CARPETA_USOAP
    {
        public T_MAE_CARPETA_USOAP()
        { }
        
        [DataMember]
        public string XID_CARPETA_DGAC { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string XID_CARPETA_ORIGEN { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public bool SELECTED { get; set; }
    }
}

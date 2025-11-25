using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_OFICIO_EVA_RPAS
    {
        public T_GENM_OFICIO_EVA_RPAS() { }

        [DataMember]
        public string XID_OFICIO_EVA_RPAS { get; set; }
        [DataMember]
        public string XID_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string XID_INFORME_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string XANO { get; set; }
        [DataMember]
        public string XJEFATURA { get; set; }
        [DataMember]
        public string DESC_ANIO { get; set; }
        [DataMember]
        public string NOM_COORDINADOR { get; set; }
        [DataMember]
        public string NOM_RESPONSABLE { get; set; }
        [DataMember]
        public string XID_FIRMA_RESPONSABLE_DGAC { get; set; }
    }
}

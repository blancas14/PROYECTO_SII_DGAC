using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INFORME_LISTA_EVA_RPAS
    {
        public T_GENM_INFORME_LISTA_EVA_RPAS() { }

        [DataMember]
        public string XID_INFORME_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string XID_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string XID_TRABAJADOR_CREA { get; set; }
        [DataMember]
        public string XID_TRABAJADOR_MODIFICA { get; set; }
        [DataMember]
        public List<T_GEND_LISTA_EVA_RPAS> l_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public string NOM_TRABAJADOR_CREA { get; set; }
        [DataMember]
        public string NOM_TRABAJADOR_MOD{ get; set; }
    }
}

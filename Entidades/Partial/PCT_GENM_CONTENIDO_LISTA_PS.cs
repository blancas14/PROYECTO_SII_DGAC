using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CONTENIDO_LISTA_PS
    {
        public T_GENM_CONTENIDO_LISTA_PS() { }

        [DataMember]
        public string XID_CONTENIDO_LISTA_PS { get; set; }

        [DataMember]
        public string XID_LISTA_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public string DESC_LISTA { get; set; }

        [DataMember]
        public string XID_INSP_CONT_LISTA_PS { get; set; }

        [DataMember]
        public bool FLG_RESULTADO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CONTENIDO_PS> l_T_MAE_TIPO_CONTENIDO_PS { get; set; }

        [DataMember]
        public List<T_MAE_FACTOR_PS> l_T_MAE_FACTOR_PS { get; set; }

        [DataMember]
        public string DESC_FACTOR { get; set; }
        
    }
}

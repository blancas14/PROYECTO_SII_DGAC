using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EVALUACION_RESULTADO
    {
        public T_GEND_EVALUACION_RESULTADO() { }
        
        [DataMember]
        public string XID_EVALUACION_RESULTADO { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMPLEMENTARIA { get; set; }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public string XID_DIMENSION_IDE { get; set; }

        [DataMember]
        public string XID_SUBDIMENSION_IDE { get; set; }

        [DataMember]
        public string XID_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public string DESC_DIMENSION { get; set; }

        [DataMember]
        public string DESC_SUBDIMENSION { get; set; }

        [DataMember]
        public string DESC_RESULTADO { get; set; }

        [DataMember]
        public bool FLG_RESULTADOS { get; set; }
        
        [DataMember]
        public List<int> l_T_Genm_SubDimension_Ide_Id { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ACCION_CORRECTIVA_NO
    {
        public T_GENM_ACCION_CORRECTIVA_NO()
        {
        }

        [DataMember]
        public string XID_ACCION_CORRECTIVA_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_CARGO_IDS { get; set; }

        [DataMember]
        public string XID_SITUACION_IDS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string ITEM { get; set; }

        [DataMember]
        public string NUM_LICENCIA_CORREC { get; set; }

        [DataMember]
        public List<T_MAE_CARGO_IDS> l_T_MAE_CARGO_IDS { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_IDS> l_T_MAE_SITUACION_IDS { get; set; }

        [DataMember]
        public List<T_GEND_COMPO_CORRECTIVA_NO> l_T_GEND_COMPO_CORRECTIVA_NO { get; set; }

        [DataMember]
        public List<T_MAE_COMPONENTE_PARTE_IDS> l_T_MAE_COMPONENTE_PARTE_IDS { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public string DESC_CARGO { get; set; }

        [DataMember]
        public string DESC_RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }
    }
}

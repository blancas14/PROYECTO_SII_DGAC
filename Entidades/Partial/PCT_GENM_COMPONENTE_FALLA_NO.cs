using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_COMPONENTE_FALLA_NO
    {
        public T_GENM_COMPONENTE_FALLA_NO()
        { }

        [DataMember]
        public string XID_COMPONENTE_FALLA_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_COMPONENTE_PARTE_IDS { get; set; }

        [DataMember]
        public string XID_CODIGO_ATA { get; set; }

        [DataMember]
        public string XID_SUB_CODIGO_ATA { get; set; }

        [DataMember]
        public string ITEM { get; set; }

        [DataMember]
        public List<T_MAE_COMPONENTE_PARTE_IDS> l_T_MAE_COMPONENTE_PARTE_IDS { get; set; }

        [DataMember]
        public List<T_MAE_CODIGO_ATA> l_T_MAE_CODIGO_ATA { get; set; }

        [DataMember]
        public List<T_MAE_SUB_CODIGO_ATA> l_T_MAE_SUB_CODIGO_ATA { get; set; }

        [DataMember]
        public List<T_GENM_COMPONENTE_FALLA_NO> l_T_GENM_COMPONENTE_FALLA_NO { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public string HORA_TSN_HORA { get; set; }

        [DataMember]
        public string HORA_TSO_HORA { get; set; }

        [DataMember]
        public string DESC_PARTE { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }
    }
}

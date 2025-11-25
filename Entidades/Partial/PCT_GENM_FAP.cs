using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_FAP
    {
        public T_GENM_FAP() { }

        [DataMember]
        public string XID_FAP { get; set; }

        [DataMember]
        public string XFECHA { get; set; }

        [DataMember]
        public string XHORA { get; set; }

        [DataMember]
        public List<T_GEND_FAP_ERROR> l_T_Gend_Fap_Error { get; set; }

        [DataMember]
        public string XID_LOCAL_MEDICO { get; set; }

        [DataMember]
        public List<T_MAE_LOCAL_MEDICO> l_T_Mae_Local_Medico { get; set; }

        [DataMember]
        public string XLOGIN { get; set; }

        public HttpPostedFileBase[] file_archivo { get; set; }
    }
}

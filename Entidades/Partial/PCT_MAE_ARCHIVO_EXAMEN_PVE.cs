using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_MAE_ARCHIVO_EXAMEN_PVE
    {
        [DataMember]
        public string XID_ARCHIVO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XP_ID_ARCHIVO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_TIPO_ARCHIVO_PVE { get; set; }

        [DataMember]
        public HttpPostedFileBase XURL_ARCHIVO { get; set; }

        [DataMember]
        public string XFEC_REG { get; set; }

        [DataMember]
        public string XFEC_ACT { get; set; }

        [DataMember]
        public bool FLG_FOLDER_PADRE { get; set; }

        [DataMember]
        public string INPUT_TARGET { get; set; }

        [DataMember]
        public string OUTPUT_TARGET { get; set; }
    }
}

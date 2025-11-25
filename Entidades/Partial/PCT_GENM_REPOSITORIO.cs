using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_REPOSITORIO
    {
        public T_GENM_REPOSITORIO()
        {
        }

        [DataMember]
        public string XID_REPOSITORIO { get; set; }

        [DataMember]
        public string XID_CARPETA_DGAC { get; set; }
        
        [DataMember]
        public string XFEC_REG { get; set; }
        
        [DataMember]
        public string XFEC_ACT { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        public List<T_MAE_CARPETA_DGAC> l_Genm_Carpeta { get; set; }

        public List<T_GENM_REPOSITORIO> l_Gend_Archivo { get; set; }
                
        public bool SELECTED { get; set; }

        public int RNUM { get; set; }

        public string user_load { get; set; }

        public HttpPostedFileBase[] DocumentoAdjunto { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public bool FLG_REGISTRAR { get; set; }

        [DataMember]
        public bool FLG_BORRAR { get; set; }

        [DataMember]
        public bool FLG_DESCARGAR { get; set; }
    }
}

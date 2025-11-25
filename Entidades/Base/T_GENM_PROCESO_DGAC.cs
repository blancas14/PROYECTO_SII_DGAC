using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PROCESO_DGAC
    {
        [DataMember]
        public int ID_PROCESO_DGAC { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int CODIGO { get; set; }

        [DataMember]
        public List<T_GEND_CORREO_PROCESO_DGAC> l_T_GEND_CORREO_PROCESO_MAIN { get; set; }

        [DataMember]
        public List<T_GEND_CORREO_PROCESO_DGAC> l_T_GEND_CORREO_PROCESO_DGAC { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_EVALUACION_ARCHIVO
    {
        [DataMember]
        public int ID_EVALUACION_ARCHIVO { get; set; }

        [DataMember]
        public int ID_EVALUACION_COMPLEMENTARIA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string ARCHIVO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public List<T_GEND_EVALUACION_ARCHIVO> l_T_GEND_EVALUACION_ARCHIVO { get; set; }
    }
}

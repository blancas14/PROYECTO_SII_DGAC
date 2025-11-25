using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FIRMA_INSP_MEDICO
    {
        public T_GEND_FIRMA_INSP_MEDICO() { }

        [DataMember]
        public string XID_FIRMA_INSP_MEDICO { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string l_Inspeccionado_Id { get; set; }

        [DataMember]
        public List<T_GEND_FIRMA_INSP_MEDICO> l_T_GEND_FIRMA_INSP_MEDICO { get; set; }

        [DataMember]
        public List<T_GEND_FIRMA_INSP_MEDICO> l_T_CORREO_INSPECCIONADO { get; set; }


    }
}

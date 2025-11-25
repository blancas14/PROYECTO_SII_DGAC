using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FIRMA_INSPECCIONADO
    {
        public T_GEND_FIRMA_INSPECCIONADO() { }

        [DataMember]
        public string XID_FIRMA_INSPECCIONADO { get; set; }

        [DataMember]
        public string XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string l_Inspeccionado_Id { get; set; }

        [DataMember]
        public bool FLG_FIRMA_INSPECCIONADO { get; set; }

        [DataMember]
        public List<T_GEND_FIRMA_INSPECCIONADO> l_T_GEND_FIRMA_INSPECCIONADO { get; set; }

        [DataMember]
        public List<T_GEND_FIRMA_INSPECCIONADO> l_T_CORREO_INSPECCIONADO { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string XID_ACTIVIDAD_DS { get; set; }

    }
}

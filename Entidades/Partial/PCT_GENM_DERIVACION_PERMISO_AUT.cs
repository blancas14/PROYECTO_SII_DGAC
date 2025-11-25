using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DERIVACION_PERMISO_AUT
    {
        public T_GENM_DERIVACION_PERMISO_AUT() { }

        [DataMember]
        public string XID_DERIVACION_PERMISO_AUT { get; set; }

        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }

        [DataMember]
        public string XID_AUTOR_EVALUA_ORIGEN { get; set; }

        [DataMember]
        public string XID_AUTOR_EVALUA_DESTINO { get; set; }

        [DataMember]
        public List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT { get; set; }

        [DataMember]
        public string USUARIO_SOLICITA { get; set; }

        [DataMember]
        public T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT { get; set; }

        [DataMember]
        public bool FLG_DERIVA_DIRECTOR { get; set; }

        [DataMember]
        public T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO { get; set; }

        [DataMember]
        public string XCONT_PERMISO { get; set; }
        
    }
}

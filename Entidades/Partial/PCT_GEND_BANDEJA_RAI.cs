using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GEND_BANDEJA_RAI
    {
        public T_GEND_BANDEJA_RAI() { }

        [DataMember]
        public string XID_BANDEJA_RAI { get; set; }

        [DataMember]
        public string XID_DATOS_RAI { get; set; }

        [DataMember]
        public string XID_AREA_RESTRICTIVA_RAI { get; set; }

        [DataMember]
        public string XID_SITUACION_NOTIFICACION { get; set; }

        [DataMember]
        public string XFECHA_ENVIO_I { get; set; }

        [DataMember]
        public string XFECHA_RECEPCION_I { get; set; }

        [DataMember]
        public string XFECHA_ENVIO_F { get; set; }

        [DataMember]
        public string XFECHA_RECEPCION_F { get; set; }

        [DataMember]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO_I { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO_F { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_NOTIFICACION> l_T_MAE_SITUACION_NOTIFICACION { get; set; }

        [DataMember]
        public HttpPostedFileBase[] file_solicitud { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> l_T_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GENM_USUARIO> l_T_GENM_USUARIO { get; set; }

        [DataMember]
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_GENM_USUARIO_INSPECTOR { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public int ID_CARGO_ENVIA { get; set; }

        [DataMember]
        public int ID_CT_ENVIA { get; set; }
    }
}

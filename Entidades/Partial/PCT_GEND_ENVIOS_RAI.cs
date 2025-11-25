using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GEND_ENVIOS_RAI
    {
        public T_GEND_ENVIOS_RAI() { }

        [DataMember]
        public string XID_ENVIOS_RAI { get; set; }

        [DataMember]
        public string XID_NOTIFICACION_RAI { get; set; }

        [DataMember]
        public HttpPostedFileBase[] file_solicitud { get; set; }

        [DataMember]
        public string XFECHA_MAXIMA { get; set; }

        [DataMember]
        public string XFECHA_ENVIO_I { get; set; }

        [DataMember]
        public string XFECHA_RECEPCION_I { get; set; }

        [DataMember]
        public string XFECHA_ENVIO_F { get; set; }

        [DataMember]
        public string XFECHA_RECEPCION_F { get; set; }

        [DataMember]
        public string F_ENVIO_I { get; set; }

        [DataMember]
        public string H_ENVIO_I { get; set; }

        [DataMember]
        public string F_RECEPCION_I { get; set; }

        [DataMember]
        public string H_RECEPCION_I { get; set; }

        [DataMember]
        public string F_ENVIO_F { get; set; }

        [DataMember]
        public string H_ENVIO_F { get; set; }

        [DataMember]
        public string F_RECEPCION_F { get; set; }

        [DataMember]
        public string H_RECEPCION_F { get; set; }

        [DataMember]
        public bool FLG_ARCHIVO { get; set; }

        [DataMember]
        public bool FLG_PASO { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_FO> l_T_MAE_SITUACION_FO { get; set; }

        [DataMember]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO_I { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO_F { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_CORREO { get; set; }

        [DataMember]
        public int ID_DATOS_RAI { get; set; }

        [DataMember]
        public int ID_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public string ID_CODIGO_RAI_l { get; set; }

        [DataMember]
        public string ID_TAXONOMIA_RAI_l { get; set; }

        [DataMember]
        public string ID_CORREOS_USUARIOS { get; set; }

        [DataMember]
        public int ID_PERFIL { get; set; }
    }
}

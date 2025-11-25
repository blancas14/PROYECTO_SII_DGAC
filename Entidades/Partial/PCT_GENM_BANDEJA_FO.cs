using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_BANDEJA_FO
    {
        public T_GENM_BANDEJA_FO() { }

        [DataMember]
        public string XID_BANDEJA_FO { get; set; }

        [DataMember]
        public string XID_NOTIFICACION_FO { get; set; }

        [DataMember]
        public HttpPostedFileBase[] file_solicitud { get; set; }

        [DataMember]
        public List<T_GEND_ARCHIVO_PLAN_ACCION_FO> l_T_GEND_ARCHIVO_PLAN_ACCION_FO { get; set; }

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
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        public string ID_CODIGO_SUCESO_l { get; set; }

        [DataMember]
        public string ID_GRUPO { get; set; }

    }
}

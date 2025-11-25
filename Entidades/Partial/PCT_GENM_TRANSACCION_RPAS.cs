using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_TRANSACCION_RPAS
    {
        [DataMember]
        public string XID_TRANSACCION_RPAS { get; set; }

        [DataMember]
        public int ID_TIPO_PERSONA_STD { get; set; }

        [DataMember]
        public string ID_TIPO_DOCUMENTO_STD { get; set; }

        [DataMember]
        public string XID_MODELO_RPAS { get; set; }

        [DataMember]
        public string XID_MARCA_RPAS { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }

        [DataMember]
        public string XID_TIPO_MOTOR_RPAS { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO
        {
            get
            {
                return (APELLIDO_PATERNO + " " + APELLIDO_MATERNO + " " + NOMBRES).Trim();
            }
        }

        [DataMember]
        public HttpPostedFileBase XURL_MAN_OPERACION { get; set; }

        [DataMember]
        public HttpPostedFileBase XURL_FOTO_AERONAVE { get; set; }

        [DataMember]
        public HttpPostedFileBase XURL_FOTO_PARACAIDAS { get; set; }

        [DataMember]
        public string DESC_TIPO_PERSONA { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string URL_MPV { get; set; }
    }
}

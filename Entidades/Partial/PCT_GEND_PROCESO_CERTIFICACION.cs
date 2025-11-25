using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PROCESO_CERTIFICACION
    {
        public T_GEND_PROCESO_CERTIFICACION(){}

        [DataMember]
        public string XID_PROCESO_CERTIFICACION { get; set; }
        [DataMember]
        public string XID_CETIFICACION { get; set; }
        [DataMember]
        public string XID_HPERSONA_JURIDICA { get; set; }
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string XID_FASE_CERTIFICACION { get; set; }
        [DataMember]
        public string XID_GIRO { get; set; }
        [DataMember]
        public string XID_SUBCLASIFICA_CERT_GIRO { get; set; }
        [DataMember]
        public string XRAP { get; set; }
        [DataMember]
        public string XHABILITACION { get; set; }
        [DataMember]
        public string XID_AUTORIZACION { get; set; }
        [DataMember]
        [DataColumn("RAZON SOCIAL", Order = 1)]
        public string RAZON_SOCIAL { get; set; }
        [DataMember]
        public string NOMBRE_COMERCIAL { get; set; }
        [DataMember]
        public string RAZON_SOCIAL_DEPEN { get; set; }
        [DataMember]
        [DataColumn("FECHA DE INICIO", Order = 4)]
        public string XFEC_INICIO_PROCESO { get; set; }
        [DataMember]
        [DataColumn("RUC", Order = 2)]
        public string RUC { get; set; }
        [DataMember]
        [DataColumn("PROCESO DE CERTIFICACION", Order = 3)]
        public string DESC_PROCESO { get; set; }
        [DataMember]
        public string DIRECCION_ALTERNATIVA { get; set; }
        [DataMember]
        public string EMAIL { get; set; }
        [DataMember]
        public string TELEFONO1 { get; set; }
        [DataMember]
        public string TELEFONO2 { get; set; }
        [DataMember]
        public string DESC_GIRO { get; set; }
        [DataMember]
        public string DESC_SUBGIRO { get; set; }
        [DataMember]
        public List<T_GENM_CONTACTO_CERTIFICACION> l_GEND_CONTATO_PROCESO { get; set; }
        [DataMember]
        public List<T_GEND_ASIG_INSPECTOR_CERTIF> l_GEND_ASIG_INSPECTOR_CERTIF { get; set; }
        [DataMember]
        public string ORDEN_FASE { get; set; }
        [DataMember]
        public int ORDEN_FASE_ACTUAL { get; set; }
        [DataMember]
        public List<T_MAE_FASE_CERTIFICACION> l_Orden_Fase { get; set; }

        #region timeline
        [DataMember]
        public string XID_HCERTIFICACION { get; set; }
        [DataMember]
        public bool FLG_NRO_CERTIFICADO { get; set; }
        [DataMember]
        public int ID_ESTADO_AUTO_CERT { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
        [DataMember]
        public string NRO_CERTIFICADO { get; set; }
        [DataMember]
        public string RESOLUCION_DIRECTORIAL { get; set; }
        #endregion

        [DataMember]
        public string XID_TUPA { get; set; }
        [DataMember]
        public string CODIGO_TUPA { get; set; }
        [DataMember]
        [DataColumn("CREADOR DEL REGISTRO", Order = 5)]
        public string USUARIO_CREADOR { get; set; }
        [DataMember]
        public string LOGIN { get; set; }
        [DataMember]
        public string FASE_CERTIFICACION_ACTUAL { get; set; }
    }
}

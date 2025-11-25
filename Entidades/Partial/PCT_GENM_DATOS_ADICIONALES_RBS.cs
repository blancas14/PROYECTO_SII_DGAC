using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_ADICIONALES_RBS
    {
        public T_GENM_DATOS_ADICIONALES_RBS() { }

        [DataMember]
        public string XID_DATOS_ADICIONALES_RBS { get; set; }

        [DataMember]
        public string XID_CERTIFICACION_ISO { get; set; }

        [DataMember]
        public string XID_COMPLEJIDAD_PSA { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_GERENTE { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_SMS { get; set; }
        
        [DataMember]
        public string XID_TIPO_DOC_QA { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_SI { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_SM { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string XFECHA_CERT_I { get; set; }

        [DataMember]
        public string XFECHA_CONTRATO_GER { get; set; }

        [DataMember]
        public string XFECHA_CONTRATO_SMS { get; set; }

        [DataMember]
        public string XFECHA_CONTRATO_QA { get; set; }

        [DataMember]
        public string XFECHA_CONTRATO_SI { get; set; }

        [DataMember]
        public string XFECHA_CONTRATO_SM { get; set; }

        [DataMember]
        public string XFECHA_ULTIMA_INSP { get; set; }

        [DataMember]
        public string XFECHA_APLICABLE { get; set; }

        [DataMember]
        public List<T_GENM_COMPLEJIDAD_PSA> l_T_GENM_COMPLEJIDAD_PSA { get; set; }

        [DataMember]
        public List<T_GENM_CERTIFICACION_ISO> l_T_GENM_CERTIFICACION_ISO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CLASIFICACION> l_T_MAE_TIPO_CLASIFICACION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_TAMANO> l_T_MAE_TIPO_TAMANO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO> l_T_MAE_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string NRO_CERTIFICADO { get; set; }

        [DataMember]
        public List<string> l_T_GENM_CERTIFICACION_ISO_Idx { get; set; }

        [DataMember]
        public List<string> l_T_GENM_COMPLEJIDAD_PSA_Idx { get; set; }

    }
}

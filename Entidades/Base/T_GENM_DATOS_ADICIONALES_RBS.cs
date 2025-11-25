using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_DATOS_ADICIONALES_RBS
    {
        [DataMember]
        public int ID_DATOS_ADICIONALES_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int ID_TIPO_CLASIFICACION { get; set; }

        [DataMember]
        public int ID_TIPO_TAMANO { get; set; }

        [DataMember]
        public DateTime? FECHA_CERT_I { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_GERENTE { get; set; }

        [DataMember]
        public string NUMERO_DOC_GERENTE { get; set; }

        [DataMember]
        public string NOMBRE_GERENTE_RES { get; set; }

        [DataMember]
        public DateTime? FECHA_CONTRATO_GER { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_SMS { get; set; }

        [DataMember]
        public string NUMERO_DOC_SMS { get; set; }

        [DataMember]
        public string NOMBRE_RES_SMS { get; set; }

        [DataMember]
        public DateTime? FECHA_CONTRATO_SMS { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_QA { get; set; }

        [DataMember]
        public string NUMERO_DOC_QA { get; set; }

        [DataMember]
        public string NOMBRE_RES_QA { get; set; }

        [DataMember]
        public DateTime? FECHA_CONTRATO_QA { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_SI { get; set; }

        [DataMember]
        public string NUMERO_DOC_SI { get; set; }

        [DataMember]
        public string NOMBRE_RES_SI { get; set; }

        [DataMember]
        public DateTime? FECHA_CONTRATO_SI { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_SM { get; set; }

        [DataMember]
        public string NUMERO_DOC_SM { get; set; }

        [DataMember]
        public string NOMBRE_RES_SM { get; set; }

        [DataMember]
        public DateTime? FECHA_CONTRATO_SM { get; set; }

        [DataMember]
        public DateTime? FECHA_ULTIMA_INSP { get; set; }

        [DataMember]
        public DateTime? FECHA_APLICABLE { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}

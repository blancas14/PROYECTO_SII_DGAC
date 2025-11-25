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
    public partial class T_GEND_CONCEPTO_PAGO_ONLINE : BEPaginacion
    {
        [DataMember]
        public int ID_PAGO_ONLINE { get; set; }

        [DataMember]
        public int ID_CONCEPTO_PAGO { get; set; }

        [DataMember]
        public int ID_LOCAL_TRAMITE_ONLINE { get; set; }

        [DataMember]
        public string CODIGO_UNICO_BN { get; set; }

        [DataMember]
        public string FEC_PAGO { get; set; }

        [DataMember]
        public string HORA_PAGO { get; set; }

        [DataMember]
        public double UIT { get; set; }

        [DataMember]
        public double MONTO_PAGO { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string TIPO_LICENCIA { get; set; }

        [DataMember]
        public string CODIGO_TUPA { get; set; }

        [DataMember]
        public string CODIGO_TRIBUTO { get; set; }

        [DataMember]
        [Display(Name = "Personal Aeronautico")]
        public string PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        [Display(Name = "Nº Documento")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Documento")]
        public string TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string LOCAL_TRAMITE { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_APTO_BANDEJA_ONLINE { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string DESCRIPCION_PAGO { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public string NRO_LICENCIA { get; set; }

        public string TIPO_TRAMITE { get; set; }

        public int ID_EMISION_CARD { get; set; }

        [DataMember]
        public string RANGO_FECHA { get; set; }

        [DataMember]
        public bool FLG_ALL_RANGE { get; set; }

        [DataMember]
        public string FEC_TRAMITE { get; set; }

        [DataMember]
        public string LOGIN_ATENCION { get; set; }

        [DataMember]
        public string FEC_ATENCION { get; set; }

        [DataMember]
        public string XID_TIPO_TRAMITE_ONLINE { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }
        [Display(Name = "Expediente")]
        public string STR_EXPEDIENTE { get; set; }
        [Display(Name = "Tipo de Práctica")]
        public List<BEEvent> l_TipoPractica { get; set; }
    }
}

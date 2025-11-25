using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_CONCEPTO_PAGO_TUPA
    {
        [DataMember]
        public int ID_CONCEPTO_PAGO_TUPA { get; set; }

        [DataMember]
        public int ID_CONCEPTO_TUPA { get; set; }

        [DataMember]
        public string CODIGO_UNICO_BN { get; set; }

        [DataMember]
        public string FECHA_PAGO { get; set; }

        [DataMember]
        public string HORA_PAGO { get; set; }

        [DataMember]
        public decimal UIT { get; set; }

        [DataMember]
        public decimal MONTO_PAGO { get; set; }

        [DataMember]
        public string CODIGO_TUPA { get; set; }

        [DataMember]
        public string CODIGO_TRIBUTO { get; set; }

        [DataMember]
        public string DESCRIPCION_PAGO { get; set; }

        [DataMember]
        public string STR_EXPEDIENTE_TUPA { get; set; }

        [DataMember]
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

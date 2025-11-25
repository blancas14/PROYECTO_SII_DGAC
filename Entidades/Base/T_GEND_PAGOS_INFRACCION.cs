using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PAGOS_INFRACCION : BEPaginacion
    {
        [DataMember]
        public int ID_PAGO_INFRACCION { get; set; }

        [DataMember]
        public int ID_DETALLE_INFRACCION { get; set; }

        [DataMember]
        public int ID_TIPO_DOC { get; set; }

        [DataMember]
        public string NUM_DOC { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public string SEGMENT_DOC { get; set; }

        [DataMember]
        public string NRO_RECIBO { get; set; }

        [DataMember]
        public decimal MONTO { get; set; }

        [DataMember]
        public DateTime FEC_PAGO { get; set; }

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

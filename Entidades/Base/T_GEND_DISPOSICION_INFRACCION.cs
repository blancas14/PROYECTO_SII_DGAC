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
    public partial class T_GEND_DISPOSICION_INFRACCION : BEPaginacion
    {
        [DataMember]
        public int ID_DISPOSICION_INFRACCION { get; set; }

        [DataMember]
        public int ID_DETALLE_INFRACCION { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string NUM_DOC_TRAMITE { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public string SEGMEN_DOC_TRAMITE { get; set; }

        [DataMember]
        public DateTime FEC_EMISION_DIS { get; set; }

        [DataMember]
        public DateTime FEC_NOTIFICACION_DIS { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_NOTI { get; set; }

        [DataMember]
        public string NUM_DOC_NOTI { get; set; }

        [DataMember]
        public int ID_ANO_NOTI { get; set; }

        [DataMember]
        public string SEGMENT_DOC_NOTI { get; set; }

        [DataMember]
        public DateTime FEC_EMISION_NOTI { get; set; }

        [DataMember]
        public int ID_TIPO_SANCION { get; set; }

        [DataMember]
        public decimal CANT_UIT { get; set; }

        [DataMember]
        public int ID_UIT { get; set; }

        [DataMember]
        public decimal MONTO_NOTIF { get; set; }

        [DataMember]
        public int CANT_TIEMPO { get; set; }

        [DataMember]
        public int ID_TIEMPO_SANCION { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_REC { get; set; }

        [DataMember]
        public string NUM_DOC_REC { get; set; }

        [DataMember]
        public int ID_ANO_REC { get; set; }

        [DataMember]
        public int ID_TIPO_RESULTADO { get; set; }

        [DataMember]
        public string OBS_RESULTADO { get; set; }

        [DataMember]
        public int ID_TIPO_PAGO { get; set; }

        [DataMember]
        public decimal PORC_BENEFICIO { get; set; }

        [DataMember]
        public decimal MONTO_PAGO { get; set; }

        [DataMember]
        public string NRO_RECIBO { get; set; }

        [DataMember]
        public DateTime FEC_PAGO { get; set; }

        [DataMember]
        public string DESC_EXPEDIENTE { get; set; }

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

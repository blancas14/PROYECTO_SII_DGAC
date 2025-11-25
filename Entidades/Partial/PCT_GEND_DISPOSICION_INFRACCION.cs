using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DISPOSICION_INFRACCION
    {

        public T_GEND_DISPOSICION_INFRACCION()
        { }

        [DataMember]
        public string XID_DISPOSICION_INFRACCION { get; set; }

        [DataMember]
        public string XID_DETALLE_INFRACCION { get; set; }

        #region CAMPOS
        
        [DataMember]
        public string XID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_NOTI { get; set; }

        [DataMember]
        public string XID_ANO_NOTI { get; set; }


        [DataMember]
        public string XID_TIPO_SANCION { get; set; }


        [DataMember]
        public string XID_TIPO_DOC_TRAMITE_RD { get; set; }

        [DataMember]
        public string XANO_RD { get; set; }

        [DataMember]
        public string MONTO_UIT { get; set; }

        [DataMember]
        public string XID_UIT { get; set; }

        [DataMember]
        public string XID_TIEMPO_SANCION { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_REC { get; set; }

        [DataMember]
        public string XID_ANO_REC { get; set; }

        [DataMember]
        public string XID_TIPO_RESULTADO { get; set; }



        [DataMember]
        public string XID_TIPO_PAGO { get; set; }

        #endregion

        #region CAMPOS PARA EL FORMULARIO EDITAR

        [DataMember]
        public string DESC_UNIDAD { get; set; }

        [DataMember]
        public string DESC_ACCION { get; set; }

        [DataMember]
        public string DESC_DOC { get; set; }

        [DataMember]
        public string STR_FEC_DOC { get; set; }

        [DataMember]
        public string STR_FEC_EMISION_DIS { get; set; }

        [DataMember]
        public string STR_FEC_NOTIFICACION_DIS { get; set; }

        [DataMember]
        public decimal XMONTO_NOTIF { get; set; }

        #endregion


        #region CAMPOS PARA LOS REPORTES


        [DataMember]
        public int ID_INFRACCION { get; set; }

        [DataMember]
        public int ID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        public int ID_UNIDAD_ACCION { get; set; }

        [DataMember]
        public string RPT_DOC_TRAMITE { get; set; }

        [DataMember]
        public string RPT_FEC_EMISION_DIS { get; set; }

        [DataMember]
        public string RPT_FEC_NOTIFICACION_DIS { get; set; }


        [DataMember]
        public string RPT_DOC_TRAMITE_S { get; set; }

        [DataMember]
        public string RPT_NUM_DOC_NOTI { get; set; }

        [DataMember]
        public string RPT_FEC_EMISION_NOTI { get; set; }

        [DataMember]
        public string RPT_DESC_SANCION { get; set; }

        [DataMember]
        public string RPT_CANTIDAD { get; set; }

        [DataMember]
        public string RPT_UNIDAD { get; set; }

        [DataMember]
        public string RPT_NUM_DOC_REC { get; set; }

        [DataMember]
        public string RPT_DESC_RESULTADO { get; set; }


        [DataMember]
        public string RPT_DESC_PAGO { get; set; }

        [DataMember]
        public string RPT_MONTO_PAGO { get; set; }

        [DataMember]
        public string RPT_NRO_RECIBO { get; set; }

        [DataMember]
        public string RPT_FEC_PAGO { get; set; }

        [DataMember]
        public string RPT_DESC_EXPEDIENTE { get; set; }

        [DataMember]
        public string RPT_OBS_RESULTADO { get; set; }

        #endregion

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{

    public partial class T_GEND_PAGOS_INFRACCION
    {
        public T_GEND_PAGOS_INFRACCION()
        { }

        [DataMember]
        public string XID_PAGO_INFRACCION { get; set; }

        [DataMember]
        public string XID_DETALLE_INFRACCION { get; set; }

        [DataMember]
        public string XID_TIPO_DOC { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string DESC_DOCPAGO { get; set; }

        [DataMember]
        public string STRFEC_PAGO { get; set; }

        [DataMember]
        public string STR_MONTO { get; set; }


        #region CAMPOS REPORTE

        [DataMember]
        public int ID_INFRACCION { get; set; }
        [DataMember]
        public string RPT_DOC_TRAMITE { get; set; }
        [DataMember]
        public string RPT_MONTO { get; set; }
        [DataMember]
        public string RPT_RECIBO { get; set; }
        [DataMember]
        public string RPT_FECHA_PAGO { get; set; }


        #endregion

    }
}

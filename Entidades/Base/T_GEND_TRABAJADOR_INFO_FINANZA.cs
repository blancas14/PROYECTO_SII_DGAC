using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_TRABAJADOR_INFO_FINANZA : BEPaginacion
    {
        [DataMember]
        public int ID_TRABAJADOR_INFO_FINANZA { get; set; }

        [DataMember]
        public int ID_HTRABAJADOR { get; set; }
        [DataMember]
        public int ID_CONTRATO_TRABAJADOR { get; set; }
        [DataMember]
        public bool FLG_BANCO_SUELDO { get; set; }
        [DataMember]
        public int ID_HPJ_BANCO_SUELDO { get; set; }
        [DataMember]
        public int ID_TIPO_CUENTA_BANCO_SUELDO { get; set; }
        [DataMember]
        public string NRO_CTA_BANCO_SUELDO { get; set; }
        [DataMember]
        public string NRO_CTA_CCI_BANCO_SUELDO { get; set; }
        [DataMember]
        public bool FLG_BANCO_AFP { get; set; }
        [DataMember]
        public int ID_HPJ_BANCO_AFP { get; set; }
        [DataMember]
        public string CUSS_AFP { get; set; }
        [DataMember]
        public DateTime FEC_AFILIACION_AFP { get; set; }
        [DataMember]
        public int  ID_TIPO_COMISION_SEGURO { get; set; }
        [DataMember]
        public int ID_HPJ_BANCO_CTS { get; set; }
        [DataMember]
        public string NRO_CUENTA_BANCO_CTS { get; set; }
        [DataMember]
        public string MONEDA_BANCO_CTS { get; set; }
        [DataMember]
        public string REG_LABORAL { get; set; }
        [DataMember]
        public string REG_PENSION { get; set; }
        [DataMember]
        public string NRO_ESSALUD { get; set; }
        [DataMember]
        public string IMEI_CELULAR { get; set; }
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

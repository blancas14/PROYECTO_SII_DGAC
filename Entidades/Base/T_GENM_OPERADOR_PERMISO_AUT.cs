using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_OPERADOR_PERMISO_AUT : BEPaginacion
    {
        [DataMember]
        public int ID_OPERADOR_PERMISO_AUT { get; set; }
        [DataMember]
        public int ID_HPJ_OPERADOR { get; set; }
        [DataMember]
        public string RUC { get; set; }
        [DataMember]
        public string RAZON_SOCIAL_OPERADOR { get; set; }
        [DataMember]
        public int ID_PAIS_OPERADOR { get; set; }
        [DataMember]
        public string DIRECCION_OPERADOR { get; set; }
        [DataMember]
        public string NUM_TELEFONO_OPERADOR { get; set; }
        [DataMember]
        public string CORREO_OPERADOR { get; set; }
        [DataMember]
        public string RAZON_SOCIAL_FACTURA { get; set; }
        [DataMember]
        public string DIRECCION_FACTURA { get; set; }
        [DataMember]
        public string CORREO_FACTURA { get; set; }
        [DataMember]
        public string NUM_TELEFONO_FACTURA { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public DateTime FEC_aCT { get; set; }
    }
}
using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_PV_FILE_RPTA_DERIVACION : BEPaginacion
    {
        [DataMember]
        public int ID_PV_FILE_RPTA_DERIVACION { get; set; }
        [DataMember]
        public string NOMBRE_REFERENCIAL { get; set; }
        [DataMember]
        public string NOMBRE_FILE { get; set; }
        [DataMember]
        public string RUTA_FILE { get; set; }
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

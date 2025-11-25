using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_FILE_EMISION_PV : BEPaginacion //ANTIGUO CONTROLADOR Y PACKAGE
    {
        [DataMember]
        public int ID_FILE_EMISION_PV { get; set; }
        [DataMember]
        public int ID_EMISION_PERMIS_VUELO_PV { get; set; }
        [DataMember]
        public string NOMBRE { get; set; }
        [DataMember]
        public string DESC_FILE { get; set; }
        [DataMember]
        public string RUTA_FILE { get; set; }
        [DataMember]
        public int ID_TIPO_FILE_EMISION { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACTT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}

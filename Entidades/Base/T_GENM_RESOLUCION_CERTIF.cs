using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial  class T_GENM_RESOLUCION_CERTIF : BEPaginacion
    {
        [DataMember]
        public int ID_RESOLUCION_CERTIF { get; set; }

        [DataMember]
        public int ID_CERTIFICACION { get; set; }

        [DataMember]
        public string NOM_FILE { get; set; }

        [DataMember]
        public string DESC_ADJUNTO { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

        [DataMember]
        public string NOM_FILE_PERMISO_OPERACION { get; set; }

        [DataMember]
        public string DESC_ADJUNTO_PERMISO_OPERACION { get; set; }

        [DataMember]
        public bool FLG_ACTIVO_PO { get; set; }

        [DataMember]
        public string NOM_FILE_ESPECIF_OPERACION { get; set; }

        [DataMember]
        public string DESC_ADJUNTO_ESPECIF_OPERACION { get; set; }

        [DataMember]
        public bool FLG_ACTIVO_EO { get; set; }

        [DataMember]
        public string NOM_FILE_RPT_CIERRE_CERTIF { get; set; }

        [DataMember]
        public string DESC_ADJUNTO_RPT_CIERRE_CERTIF { get; set; }

        [DataMember]
        public bool FLG_ACTIVO_RCC { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public string STR_FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}

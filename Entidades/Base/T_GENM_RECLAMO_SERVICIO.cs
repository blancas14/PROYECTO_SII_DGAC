using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_RECLAMO_SERVICIO : BEPaginacion
    {
        [DataMember]
        public int ID_RECLAMO_SERVICIO { get; set; }

        [DataMember]
        public int ID_TIPO_REGISTRO_SERVICIO { get; set; }

        [DataMember]
        public int ID_PANEL_SERVICIO { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string APELLIDOS { get; set; }

        [DataMember]
        public string  CORREO { get; set; }

        [DataMember]
        public string  TELEFONO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public DateTime FEC_RECLAMO { get; set; }
    }
}

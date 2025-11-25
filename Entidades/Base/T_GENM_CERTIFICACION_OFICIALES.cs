using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_CERTIFICACION_OFICIALES : BEPaginacion
    {
        [DataMember]
        public int ID_CERTIFICACION_OFICIALES { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_RAP_CERTI_OFI { get; set; }

        [DataMember]
        public int ID_ESTADO_CERTI_OFI { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        public string COD_CERTIFICACION_OFICIALES { get; set; }

        [DataMember]
        public int VIGENCIA { get; set; }

        [DataMember]
        public DateTime FECHA_EXPEDICION { get; set; }

        [DataMember]
        public DateTime FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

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

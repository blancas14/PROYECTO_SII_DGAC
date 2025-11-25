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
    public partial  class T_GENM_FIRMA_RESPONSABLE_DGAC
    {
        [DataMember]
        public int ID_FIRMA_RESPONSABLE_DGAC { get; set; }
        [DataMember]
        public int ID_UNIDAD_ORGANICA { get; set; }
        [DataMember]
        public int ID_USUARIO { get; set; }
        [DataMember]
        public int ID_CARGO { get; set; }
        [DataMember]
        public bool FLG_ENCARGATURA { get; set; }
        [DataMember]
        public string NOM_FIRMA { get; set; }
        [DataMember]
        public string RUTA_FIRMA { get; set; }
        [DataMember]
        public byte[] IMG_CONTINGENCIA { get; set; }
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

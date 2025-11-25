using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial  class T_GEND_ARCHIVO_DIGITAL_JIAC : BEPaginacion
    {
        [DataMember]
        public int ID_ARCHIVO_DIGITAL_JIAC { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_JIAC { get; set; }

        [DataMember]
        public int ID_INFRACCION { get; set; }

        [DataMember]
        public string  NOM_ARCHIVO { get; set; }

        [DataMember]
        public string NOM_FILE { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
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

        [DataMember]
        public int ROW { get; set; }

        [DataMember]
        public string STR_USUARIO_REG { get; set; }
    }
}

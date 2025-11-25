using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FIRMA_INSP_LISTA_MED
    {
        [DataMember]
        public int ID_FIRMA_INSP_LISTA_MED { get; set; }

        [DataMember]
        public int ID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
        public byte[] FIRMA { get; set; }

        [DataMember]
        public string FOTO_INSPECTOR { get; set; }
    }
}

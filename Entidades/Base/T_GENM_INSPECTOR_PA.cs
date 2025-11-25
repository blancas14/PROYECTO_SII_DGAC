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
    public partial class T_GENM_INSPECTOR_PA : BEPaginacion
    {
        [DataMember]
        public int ID_INSPECTOR_PA {get;set;}

        [DataMember]
        public char FLG_DATO_PN { get; set; }

        [DataMember]
        public string DESC_INSPECTOR { get; set; }

        [DataMember]
        public int ID_PERSONA_NATUTAL { get; set; }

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
        public int ID_OLD { get; set; }  



    }
}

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
    public partial class T_GEND_DISCREPANCIA_PAC_DS
    {
        [DataMember]
        public int ID_DISCREPANCIA_PAC_DS { get; set; }

        [DataMember]
        public int ID_PAC_DS { get; set; }

        [DataMember]
        public int ID_INSPECCION { get; set; }

        [DataMember]
        public int ID_DISCREPANCIA { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public DateTime FECHA_INICIO { get; set; }

        [DataMember]
        public DateTime FECHA_FIN { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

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
    }
}

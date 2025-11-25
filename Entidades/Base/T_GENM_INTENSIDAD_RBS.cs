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
    public partial class T_GENM_INTENSIDAD_RBS : BEPaginacion
    {
        [DataMember]
        public int ID_INTENSIDAD_RBS { get; set; }

        [DataMember]
        public string FILA_PERIORICIDAD { get; set; }

        [DataMember]
        public int ID_TIPO_INSTENSIDAD_RBS { get; set; }
                
        [DataMember]
        public string VALOR { get; set; }

        [DataMember]
        public string COLOR { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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

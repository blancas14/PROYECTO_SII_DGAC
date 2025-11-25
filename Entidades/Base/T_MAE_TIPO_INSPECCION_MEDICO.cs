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
    public partial class T_MAE_TIPO_INSPECCION_MEDICO : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_INSPECCION_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Color")]
        public string COLOR { get; set; }
                
        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Giro")]
        public List<int> ID_GIROS { get; set; }

        [DataMember]
        public int GIRO { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_T_GENM_GIRO { get; set; }
    }
}

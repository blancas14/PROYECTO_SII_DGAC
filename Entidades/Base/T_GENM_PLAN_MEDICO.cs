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
    public partial class T_GENM_PLAN_MEDICO : BEPaginacion
    {
        [DataMember]
        public int ID_PLAN_PLAN_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Año")]
        public int ID_ANO { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Estado")]
        public int ID_ESTADO_PLAN_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Límite Modificación")]        
        public DateTime FECHA_LIMITE_MODIFICACION { get; set; }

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

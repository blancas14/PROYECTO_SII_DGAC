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
    public partial class T_MAE_CIERRE_PV
    {
        [DataMember]
        public int ID_CIERRE_PV { get; set; }

        [DataMember]
        public int ANIO { get; set; }
        
        [DataMember]
        [Display(Name = "Mes")]
        public int ID_MES { get; set; }

        [DataMember]
        [Display(Name = "Fecha Cierre")]
        public DateTime FECHA_CIERRE { get; set; }
                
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

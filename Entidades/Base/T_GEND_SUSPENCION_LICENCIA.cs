using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_SUSPENCION_LICENCIA 
    {
        [DataMember]
        public int ID_SUSPENCION_LICENCIA { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Fecha Suspención")]
        public DateTime FECHA_SUSPENCION { get; set; }

        [DataMember]
        [Display(Name="Motivo")]
        public string MOTIVO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }        

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }
        
        
        
    }
}

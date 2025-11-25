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
    public partial class T_MAE_PERMISO_CARPETA
    {
        [DataMember]
        public int ID_PERMISO_CARPETA { get; set; }
        
        [DataMember]
        [Display(Name = "Descripcion")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string ICONO { get; set; }

        [DataMember]
        public string CLASE { get; set; }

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

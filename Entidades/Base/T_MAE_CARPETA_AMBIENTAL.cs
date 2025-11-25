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
    public partial class T_MAE_CARPETA_AMBIENTAL : BEPaginacion
    {
        [DataMember]
        public int ID_CARPETA_DGAC { get; set; }

        [DataMember]
        [Display(Name = "Descripcion")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Acordeon?")]
        public bool FLG_ACORDEON { get; set; }

        [DataMember]
        [Display(Name = "Acordeon?")]
        public string STR_ACORDEON { get; set; }

        [DataMember]
        public string ORDEN { get; set; }

        public int ID_CARPETA_ORIGEN { get; set; }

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
        public bool FLG_EDITAR { get; set; }
    }
}

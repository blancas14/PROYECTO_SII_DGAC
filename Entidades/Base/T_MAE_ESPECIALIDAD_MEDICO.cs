using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESPECIALIDAD_MEDICO : BEPaginacion
    {
        [DataMember]
        public int ID_ESPECIALIDAD_MEDICO { get; set; }
        [DataMember]
        [Display(Name = "Nombre de la Especialidad")]
        public string DESCRIPCION { get; set; }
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

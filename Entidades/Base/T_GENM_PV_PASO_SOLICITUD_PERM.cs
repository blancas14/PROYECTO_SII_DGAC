using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_PV_PASO_SOLICITUD_PERM : BEPaginacion
    {
        [DataMember]
        public int ID_PV_PASO_SOLICITUD_PERM { get; set; }
        [DataMember]
        public int ID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        [Display(Name = "N° de Paso:")]
        public int PASO { get; set; }
        [DataMember]
        public int ID_PV_SITUACION_PERMISO { get; set; }
        [DataMember]
        [Display(Name = "Observación:")]
        public string OBSERVACIONES { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        [Display(Name = "Usuario:")]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        [Display(Name = "Fecha:")]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}

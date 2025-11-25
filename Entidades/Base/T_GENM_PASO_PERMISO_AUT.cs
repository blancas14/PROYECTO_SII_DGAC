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
    public partial class T_GENM_PASO_PERMISO_AUT : BEPaginacion
    {
        [DataMember]
        public int ID_PASO_PERMISO_AUT { get; set; }
        [DataMember]
        [Display(Name = "N° de Paso :")]
        public int PASO { get; set; }
        [DataMember]
        public int ID_PERMISO_VUELO { get; set; }
        [DataMember]
        public int ID_SITUACION_PERMISO_AUT { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        [Display(Name = "Usuario :")]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        [Display(Name = "Fecha :")]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
        [DataMember]
        public int CONT_PERMISO { get; set; }
        [DataMember]
        [Display(Name="Observación :")]
        public string OBS_PASO { get; set; }

    }
}

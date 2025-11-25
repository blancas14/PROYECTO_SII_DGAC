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
    public partial class T_GENM_ASIG_INSPECCION_PA : BEPaginacion
    {
        [DataMember]
        public Int32 ID_ASIG_INSPECCION_PA { get; set; }

        [DataMember]
        public Int32 ID_AERONAVE_PA { get; set; }

        [DataMember]
        public Int32 CONTREGISTRO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Asignación")]
        [Required(ErrorMessage = "Debe ingresar la fecha de asignación")]
        public DateTime FECHA_ASIGNACION { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        [Required(ErrorMessage = "Debe ingresar la observación")]
        [MaxLength(200, ErrorMessage = "El campo observación no debe exceder 200 caracteres")]
        [MinLength(3, ErrorMessage = "El campo observación debe ser mayor a 3 caracteres")]
        public string OBSERVACION { get; set; }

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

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
    public partial class T_GENM_TRABAJADOR_EXPERIENCIA : BEPaginacion
    {
        [DataMember]
        public int ID_TRABAJADOR_EXPERIENCIA { get; set; }
        [DataMember]
        public int ID_HTRABAJADOR { get; set; }
        [DataMember]
        [Display(Name="Institución")]
        [Required]
        public string ENTIDAD_CONOCIMIENTO { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Inicio")]
        [Required]
        public string FECHA_INGRESO { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Término")]
        [Required]
        public string FECHA_TERMINO { get; set; }
        [DataMember]
        [Display(Name = "Cargo")]
        [Required]
        public string DESC_CARGO { get; set; }
        [DataMember]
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

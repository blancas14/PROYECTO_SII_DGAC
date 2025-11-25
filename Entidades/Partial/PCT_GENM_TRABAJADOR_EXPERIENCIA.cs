using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TRABAJADOR_EXPERIENCIA
    {
        public T_GENM_TRABAJADOR_EXPERIENCIA() { }

        [DataMember]
        public string XID_TRABAJADOR_EXPERIENCIA { get; set; }
        [DataMember]
        public string XID_HTRABAJADOR { get; set; }
        [DataMember]
        [Required]
        [Display(Name = "Trabajador")]
        public string XID_TRABAJADOR { get; set; }
        [DataMember]
        [Required]
        [Display(Name = "Tipo de Institución")]
        public string TIPO_INSTITUCION { get; set; }

        [DataMember]
        public string NOMBRE_FILE { get; set; }
        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }
        [DataMember]
        public string NUM_MESES { get; set; }
        [DataMember]
        public string DESC_TIPO_INSTITUCION { get; set; }
        [DataMember]
        public int ID_TRABAJADOR_FILE_EXP { get; set; }
        [DataMember]
        public string XID_TRABAJADOR_FILE_EXP { get; set; }
        [DataMember]
        public Decimal CANTIDAD { get; set; }
    }
}

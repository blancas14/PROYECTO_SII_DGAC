using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TRABAJADOR : BEPaginacion
    {
        public int ID_TRABAJADOR { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Persona Natural es obligatorio")]
        public int ID_PERSONA_NATURAL { get; set; }

        [Required]
        [Display(Name = "Coordinación Técnica")]
        public int ID_COORDINACION_TECNICA { get; set; }

        [Required]
        [Display(Name = "Dirección MTC")]
        public int ID_DIRECCION_MTC { get; set; }

        [Required]
        [Display(Name = "Cargos")]
        public int ID_CARGO { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public DateTime FEC_ACT { get; set; }

        [Display(Name = "Es un Trabajador Activo?")]
        public bool FLG_ESTADO { get; set; }

        [Display(Name = "Fecha Contratación")]
        [Required]
        [DataType(DataType.Date)]
        public string FEC_CONTRATO { get; set; }

        [Display(Name = "Fecha Fin")]
        [DataType(DataType.Date)]
        public string FEC_FIN { get; set; }

        [Display(Name = "Nro Contrato")]
        public string NUM_CONTRATO { get; set; }

        [Required]
        [Display(Name = "Especialidad")]
        public string ID_ESPECIALIDAD { get; set; }
        
        [Required]
        [Display(Name = "Contrato")]
        public int ID_TIPO_CONTRATO { get; set; }

        [Display(Name = "Observacion")]
        public string OBSERVACION { get; set; }

        [DataMember]
        public T_GENM_CONTACTO_PNATURAL o_Contactro_PN { get; set; }


        [DataMember]
        public string STR_CARGO_DGAC { get; set; }

        [Required]
        [Display(Name = "Cargo")]
        public string ID_CARGO_DGAC { get; set; }

        [DataMember]
        [Display(Name = "Nro. CAS")]
        public string  NUM_CAS { get; set; }

        [Required]
        [Display(Name = "Coordinacion Tecnica")]
        public int ID_COORDINACION_TECNICA_RRHH { get; set; }

        [Required]
        [Display(Name = "Dirección MTC")]
        public int ID_DIRECCION_MTC_RRHH { get; set; }

        [Display(Name = "Fecha Resolución")]
        [DataType(DataType.Date)]
        public string FEC_RESOLUCION { get; set; }

        [Display(Name="Nro. Plaza")]
        public string NRO_PLAZA { get; set; }

        [Display(Name="Fecha de Cese")]
        [DataType(DataType.Date)]
        public string FEC_CESE { get; set; }

        [DataMember]
        public bool FLG_BANCO_SUELDO { get; set; }

        [DataMember]
        public bool FLG_BANCO_AFP { get; set; }
        [DataMember]
        public string DESC_RESOLUCION { get; set; }

        [DataMember]
        public string  OBS_CESE { get; set; }
        [DataMember]
        public bool FLG_CESE_CONTRATO { get; set; }
    }
}

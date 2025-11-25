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
    public partial class T_GENM_HORA : BEPaginacion 
    {
        [DataMember]
        public int ID_HORA { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Personal Aeronautico")]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Mes")]
        public int ID_MES { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Año")]
        public int ID_ANO { get; set; }

        [DataMember]
        [Required]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Required]
        public int ID_TRIPULACION { get; set; }

        [DataMember]
        [Required]
        public int ID_TIPO_AERONAVE_MODELO { get; set; }

        [DataMember]
        [Required]
        public int ID_TIPO_FUNCION { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "Total Hora")]
        public int HORAH { get; set; }

        [DataMember]
        [Range(0, 59)]
        [Display(Name = "Minutos Total Hora")]
        public int HORAM { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "IFR")]
        public int IFRH { get; set; }

        [DataMember]
        [Range(0, 59)]
        [Display(Name = "Minutos IFR")]
        public int IFRM { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "Simulacion")]
        public int SIMUH { get; set; }

        [DataMember]
        [Range(0, 59)]
        [Display(Name = "Minutos Simulacion")]
        public int SIMUM { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "Diurno")]
        public int DIURH { get; set; }

        [DataMember]
        [Range(0, 59, ErrorMessage = "El campo Nocturno es mayor que el Total Hora")]
        [Display(Name = "Minutos Diurno")]
        public int DIURM { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "Nocturno")]
        public int NOCTH { get; set; }

        [DataMember]
        [Range(0, 59)]
        [Display(Name = "Minutos Nocturno")]
        public int NOCTM { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "Instructor")]
        public int INSTRUH { get; set; }

        [DataMember]
        [Range(0, 59)]
        [Display(Name = "Minutos Instructor")]
        public int INSTRUM { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "INSTOR.")]
        public int INSTORH { get; set; }

        [DataMember]
        [Range(0, 59)]
        [Display(Name = "Minutos INSTOR.")]
        public int INSTORM { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "Internacional")]
        public int INTERH { get; set; }

        [DataMember]
        [Range(0, 59)]
        [Display(Name = "Minutos Internacional")]
        public int INTERM { get; set; }

        [DataMember]
        [Range(0, Int32.MaxValue, ErrorMessage = "El campo {0} es Invalido")]
        [Display(Name = "Reforsada")]
        public int REFORH { get; set; }

        [DataMember]
        [Range(0, 59)]
        [Display(Name = "Minutos Reforsada")]
        public int REFORM { get; set; }

        [DataMember]
        public DateTime FEC_DESDE { get; set; }

        [DataMember]
        public DateTime FEC_HASTA { get; set; }

        [DataMember]
        public DateTime FEC_REGIS { get; set; }

        [DataMember]
        public DateTime FEC_ULT_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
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

        public bool FLG_CONVALIDACION { get; set; }

        public bool FLG_HISTORICO { get; set; }
    }
}

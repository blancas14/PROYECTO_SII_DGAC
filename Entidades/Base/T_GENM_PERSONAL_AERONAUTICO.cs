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
    public partial class T_GENM_PERSONAL_AERONAUTICO : BEPaginacion 
    {
        [DataMember]
        [Display(Name = "Codigo")]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        [Display(Name = "Nº Legajo")]
        public string NRO_LEGAJO { get; set; }

        [DataMember]
        [Display(Name = "Color de Cabello")]
        public int ID_COLOR_CABELLO { get; set; }

        [DataMember]
        [Display(Name = "Color de Ojos")]
        public int ID_COLOR_OJOS { get; set; }

        [DataMember]
        [Display(Name = "Estatura")]
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Estatura debe ser mayor que 0")]
        public double ESTATURA { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Peso")]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Peso debe ser mayor que 0")]
        public double PESO { get; set; }

        [DataMember]
        [Display(Name = "Ocupación")]
        public string OCUPACION { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

        [DataMember]
        public bool FLG_EXTRANJERO { get; set; }

        [DataMember]
        [Display(Name = "IMC")]
        public double MASA_CORPORAL { get; set; }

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

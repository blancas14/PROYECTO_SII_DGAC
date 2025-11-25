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
    public partial class T_MAE_AERODROMO : BEPaginacion
    {
        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        public string ID_DEPARTAMENTO { get; set; }

        [DataMember]
        public string ID_PROVINCIA { get; set; }

        [DataMember]
        public string ID_DISTRITO { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Debe Ingresar la descripción")]
        [MaxLength(100, ErrorMessage = "El campo descripción no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo descrición debe ser mayor a 3 caracteres")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "IATA")]
        [Required(ErrorMessage = "Debe Ingresar la descripción")]
        [MaxLength(100, ErrorMessage = "El campo IATA no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo IATA debe ser mayor a 3 caracteres")]
        public string IATA { get; set; }

        [DataMember]
        [Display(Name = "OACI")]
        [Required(ErrorMessage = "Debe Ingresar la descripción")]
        [MaxLength(100, ErrorMessage = "El campo OACI no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo OACI debe ser mayor a 3 caracteres")]
        public string OACI { get; set; }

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
        public string LAT_ORIENTACION { get; set; }
        [DataMember]
        public string LAT_GRADO { get; set; }
        [DataMember]
        public string LAT_MIN { get; set; }
        [DataMember]
        public string LAT_SEG { get; set; }

        [DataMember]
        public string LONG_ORIENTACION { get; set; }
        [DataMember]
        public string LONG_GRADO { get; set; }
        [DataMember]
        public string LONG_MIN { get; set; }
        [DataMember]
        public string LONG_SEG { get; set; }

        [DataMember]
        public string DESC_ELEVACION { get; set; }
        [DataMember]
        public string DESC_TEMPERATURA { get; set; }
        [DataMember]
        public string DESC_HORAS_FUNC { get; set; }
        [DataMember]
        public string DESC_PLAT_SUPERFICIE { get; set; }
        [DataMember]
        public string DESC_PLAT_RESISTENCIA { get; set; }
        [DataMember]
        public string DESC_RODAJE_ANCHURA { get; set; }
        [DataMember]
        public string DESC_RODAJE_SUPERFICIE { get; set; }
        [DataMember]
        public string DESC_RODAJE_RESISTENCIA { get; set; }
        [DataMember]
        public string DESC_COOR_AREA_HELICOP { get; set; }
        [DataMember]
        public string DESC_ELEV_AREA_HELICOP { get; set; }
        [DataMember]
        public string DESC_DIMEN_AREA_HELICOP { get; set; }
        
    }
}

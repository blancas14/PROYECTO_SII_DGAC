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
    public partial class T_GENM_DIRECCION : BEPaginacion 
    {

        [DataMember]
        public int ID_DIRECCION_PERSONA_NAT { get; set; }

        [DataMember]
        public int ID_DIRECCION { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar el tipo de vía")]
        public int ID_TIPO_VIA { get; set; }
        
        [DataMember]
        [Display(Name = "Nombre Vía")]
        [Required(ErrorMessage = "Debe ingresar el nombre de la vía")]
        public string NOMBRE_VIA { get; set; }

        [DataMember]
        [Display(Name = "Nro. Puerta")]
        [RegularExpression("[0-9]{1,9}", ErrorMessage = "Nro. Puerta: Solo números")]
        public string NRO_PUERTA { get; set; }
        
        
        [DataMember]
        [Display(Name = "Piso")]
        [RegularExpression("[0-9]{1,9}", ErrorMessage = "Piso: Solo números")]
        public string PISO { get; set; }
      
        [DataMember]
        [Display(Name = "Nro. Interior")]
        [RegularExpression("[0-9]{1,9}", ErrorMessage = "Nro. Interior: Solo números")]
        public string NRO_INTERIOR { get; set; }

        [DataMember]
        //[Required(ErrorMessage = "Debe Seleccionar el Tipo de Habilitación Urbana")]
        public int ID_TIPO_HABILITACION_URBANA { get; set; }

        [DataMember]
        [Display(Name = "Zona")]
        //[Required(ErrorMessage = "Debe ingresar el nombre")]
        public string HABILITACION_URBANA { get; set; }

        [Display(Name = "Observación")]
        //[Required(ErrorMessage = "Debe ingresar el nombre")]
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

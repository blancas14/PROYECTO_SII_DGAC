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
    public partial class T_GENM_DOCUMENTO : BEPaginacion
    {
        [DataMember]
        public int ID_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Dirección MTC")]
        public int ID_DIRECCION_MTC { get; set; }

        [DataMember]
        [Display(Name = "Coordinación Tecnica")]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public int ID_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Persona Juridica")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Codigo Documento")]
        public string CODIGO_DOCUMENTO { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Nomenclatura")]
        [MaxLength(50, ErrorMessage = "El campo Nomenclatura debe ser un texto con una longitud máxima de '50'.")]
        public string NOMENCLATURA { get; set; }

        [DataMember]
        [Display(Name = "Descripcion")]
        [MaxLength(250, ErrorMessage = "El campo Nomenclatura debe ser un texto con una longitud máxima de '250'.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Fase Documento")]
        public string FASE_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Ruta Documento")]
        public string RUTA_DOCUMENTO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Licencia")]
        public int ID_LICENCIA { get; set; }

    }
}

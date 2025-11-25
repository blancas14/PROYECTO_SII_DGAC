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
    public partial class T_GENM_DATOS_TEC_AERONAVE_PA : BEPaginacion
    {
        [DataMember]
        public int ID_DATOS_TEC_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_CATEGORIA_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_UTIL_AERONAVE_RAP_PA { get; set; }

        [DataMember]
        public int ID_TIPO_SERVICIO_PA { get; set; }

        [DataMember]
        public int ID_UNIDAD_PESO_BASICO_VACIO { get; set; }

        [DataMember]
        public int ID_UNIDAD_PESO_OPERACIONAL_BAS { get; set; }

        [DataMember]
        public int ID_UNIDAD_PESO_MAXIMO_TAXEO { get; set; }

        [DataMember]
        public int ID_UNIDAD_MAXIMO_DECOLAJE { get; set; }

        [DataMember]
        public int ID_UNIDAD_MAXIMO_ATERRIZAJE { get; set; }

        [DataMember]
        public int ID_UNIDAD_MAXIMO_CERO_COMBUSTI { get; set; }

        [DataMember]
        [Display(Name = "Peso Básico Vacio")]
        public decimal PESO_BASICO_VACIO { get; set; }

        [DataMember]
        [Display(Name = "Peso Operacional Básico")]
        public decimal PESO_OPERACIONAL_BASICO { get; set; }

        [DataMember]
        [Display(Name = "Peso Máximo de Taxeo")]
        public decimal PESO_MAXIMO_TAXEO { get; set; }

        [DataMember]
        [Display(Name = "Peso Máximo de Decolaje")]
        public decimal PESO_MAXIMO_DECOLAJE { get; set; }

        [DataMember]
        [Display(Name = "Peso Máximo de Aterrizaje")]
        public decimal PESO_MAXIMO_ATERRIZAJE { get; set; }

        [DataMember]
        [Display(Name = "Peso Máximo Cero Combustible")]
        public decimal PESO_MAXIMO_CERO_COMBUSTIBLE { get; set; }

        [DataMember]
        [Display(Name = "Certif. Tipo Num.")]
        [MaxLength(18, ErrorMessage = "El campo descripción no debe exceder 18 caracteres")]
        public string CERTIFICADO_TIPO_NUM { get; set; }

        [DataMember]
        [Display(Name = "Revisión Num.")]
        [MaxLength(18, ErrorMessage = "El campo descripción no debe exceder 18 caracteres")]
        public string REVISION_NUM { get; set; }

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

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
    public partial class T_GEND_HELICOP_ROTOR_PRI_PA : BEPaginacion
    {
        [DataMember]
        public int ID_HELICOP_ROTOR_PRI_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_POS_HC_ROTOR_PRI_PA { get; set; }

        [DataMember]
        [Display(Name = "Número de Parte")]
        [Required(ErrorMessage = "Debe Ingresar el número de parte")]
        [MaxLength(100, ErrorMessage = "El campo número de serie no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo número de parte de serie debe ser mayor a 3 caracteres")]
        public string NUMERO_PARTE { get; set; }

        [DataMember]
        [Display(Name = "Número de Serie")]
        [Required(ErrorMessage = "Debe Ingresar el número de serie")]
        [MaxLength(100, ErrorMessage = "El campo número de serie no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo número de serie debe ser mayor a 3 caracteres")]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        [Display(Name = "TSN")]
        [Required(ErrorMessage = "Debe Ingresar el TSN")]
        public int TSN { get; set; }

        [DataMember]
        [Display(Name = "CSN")]
        [Required(ErrorMessage = "Debe Ingresar el CSN")]
        public int CSN { get; set; }

        [DataMember]
        [Display(Name = "Fecha Limite SN")]
        [Required(ErrorMessage = "Debe Ingresar la Fecha Limite SN")]
        public string FECHA_LIMITE_SN { get; set; }

        [DataMember]
        [Display(Name = "TBO")]
        [Required(ErrorMessage = "Debe Ingresar el TBO")]
        public int TBO { get; set; }

        [DataMember]
        [Display(Name = "CBO")]
        [Required(ErrorMessage = "Debe Ingresar el CBO")]
        public int CBO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Limite BO")]
        [Required(ErrorMessage = "Debe Ingresar la Fecha Limite BO")]
        public string FECHA_LIMITE_BO { get; set; }

        [DataMember]
        [Display(Name = "TSO")]
        [Required(ErrorMessage = "Debe Ingresar el TSO")]
        public int TSO { get; set; }

        [DataMember]
        [Display(Name = "CSO")]
        [Required(ErrorMessage = "Debe Ingresar el CSO")]
        public int CSO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Limite SO")]
        [Required(ErrorMessage = "Debe Ingresar la Fecha Limite SO")]
        public string FECHA_LIMITE_SO { get; set; }

        [DataMember]
        [Display(Name = "Vida Limite Horas")]
        [Required(ErrorMessage = "Debe Ingresar la vida limite")]
        [MaxLength(18, ErrorMessage = "El campo vida limite no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo vida limite debe ser mayor a 3 caracteres")]
        public string VIDA_LIMITE_HORAS { get; set; }

        [DataMember]
        [Display(Name = "Vida Limite Ciclo")]
        [Required(ErrorMessage = "Debe Ingresar la vida limite")]
        [MaxLength(18, ErrorMessage = "El campo vida limite no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo vida limite debe ser mayor a 3 caracteres")]
        public string VIDA_LIMITE_CICLO { get; set; }

        [DataMember]
        [Display(Name = "Remanente Horas")]
        [Required(ErrorMessage = "Debe Ingresar el remanente")]
        [MaxLength(18, ErrorMessage = "El campo remanente no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo remanente debe ser mayor a 3 caracteres")]
        public string REMANENTE_HORAS { get; set; }

        [DataMember]
        [Display(Name = "Fecha Vida Limite")]
        [Required(ErrorMessage = "Debe Ingresar la Fecha Vida Limite ")]
        public string FECHA_VIDA_LIMITE { get; set; }

        [DataMember]
        [Display(Name = "Remanente Ciclo")]
        [Required(ErrorMessage = "Debe Ingresar el remanente")]
        [MaxLength(18, ErrorMessage = "El campo remanente no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo remanente debe ser mayor a 3 caracteres")]
        public string REMANENTE_CICLO { get; set; }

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

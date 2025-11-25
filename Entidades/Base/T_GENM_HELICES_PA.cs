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
    public partial class T_GENM_HELICES_PA : BEPaginacion
    {
        [DataMember]
        public int ID_HELICES_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_POSICION_HELICES_PA { get; set; }

        [DataMember]
        public int ID_MODELO_PA { get; set; }

        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }

        [DataMember]
        public int ITEM { get; set; }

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
        [Display(Name = "Vida Limite")]
        [Required(ErrorMessage = "Debe Ingresar la vida limite")]
        [MaxLength(18, ErrorMessage = "El campo vida limite no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo vida limite debe ser mayor a 3 caracteres")]
        public string VIDA_LIMITE_HORAS { get; set; }

        [DataMember]
        [Display(Name = "Fecha Ultimo OH")]
        [Required(ErrorMessage = "Debe Ingresar la fecha de  ultimo OH")]
        public string FECHA_ULTIMO_OH { get; set; }

        [DataMember]
        [Display(Name = "Remanente")]
        [Required(ErrorMessage = "Debe Ingresar el remanente")]
        public int REMANENTE_HORAS { get; set; }

        [DataMember]
        [Display(Name = "Numero Parte")]
        [Required(ErrorMessage = "Debe Ingresar el Numero")]
        public string NUMERO_PARTE { get; set; }

        [DataMember]
        public string VIDA_LIMITE_CICLO { get; set; }

        [DataMember]
        public string FECHA_VIDA_LIMITE { get; set; }

        [DataMember]
        public int REMANENTE_CICLO { get; set; }
        [DataMember]
        public int REMANENTE_DIAS { get; set; }

        [DataMember]
        public int VIDA_LIMITE_MINUTO { get; set; }
        [DataMember]
        public int TSN_MINUTO { get; set; }
        [DataMember]
        public int TBO_MINUTO { get; set; }
        [DataMember]
        public int TSO_MINUTO { get; set; }
        [DataMember]
        public int REMANENTE_MINUTO { get; set; }
        [DataMember]
        public string FECHA_TURNM { get; set; }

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
        public string VIDA_LIMITE_CALENDARIO_HELICE { get; set; }

        [DataMember]
        public string FECHA_FABRICACION_HELICE { get; set; }
    }
}

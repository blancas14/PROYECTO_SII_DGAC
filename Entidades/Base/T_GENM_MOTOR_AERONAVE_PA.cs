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
    public partial class T_GENM_MOTOR_AERONAVE_PA : BEPaginacion
    {
        [DataMember]
        public int ID_MOTOR_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_POSICION_MOTOR_PA { get; set; }

        [DataMember]
        public int ID_MODELO_PA { get; set; }

        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }

        [DataMember]
        public int REMANENTE_DIAS { get; set; }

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
        [Display(Name = "Identificar Disco Limitante")]
        [Required(ErrorMessage = "Debe Ingresar el identificador de disco limitante")]
        [MaxLength(18, ErrorMessage = "El campo identificador de disco limitante no debe exceder 100 caracteres")]
        [MinLength(3, ErrorMessage = "El campo identificador de disco limitante debe ser mayor a 3 caracteres")]
        public string IDENTIFICADOR_DISCO_LIMITANTE { get; set; }

        [DataMember]
        [Display(Name = "Remanente")]
        [Required(ErrorMessage = "Debe Ingresar el remanente")]
        public int REMANENTE_HORAS { get; set; }

        [DataMember]
        public string NUMERO_PARTE { get; set; }

        [DataMember]
        public string VIDA_LIMITE_CICLO { get; set; }

        [DataMember]
        public string FECHA_VIDA_LIMITE { get; set; }

        [DataMember]
        public int REMANENTE_CICLOS { get; set; }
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

        public string FECHA_TURNM { get; set; }
        public string FECHA_CURM { get; set; }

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
        public string VIDA_LIMITE_CALENDARIO { get; set; }

        [DataMember]
        public string FECHA_FABRICACION_MOTOR { get; set; }

    }
}

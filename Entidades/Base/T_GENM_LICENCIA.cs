using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GENM_LICENCIA : BEPaginacion
    {
        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Licencia")]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Nro. Licencia")]
        [Required(ErrorMessage = "Debe ingresar el número de licencia")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Nro. Licencia: Ingrese solo números")]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Fecha Expedición")]
        [Required(ErrorMessage = "Debe ingresar una fecha de expedición válida")]
        public string FECHA_EXPEDICION { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Tipo Restricción")]
        public int ID_TIPO_RESTRICCION { get; set; }

        [DataMember]
        [Display(Name = "Procedencia")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Estado de la Emision del CARD")]
        public int ID_ESTADO_CARD { get; set; }
        
        [DataMember]
        [Display(Name = "Convalidación")]
        public bool FLG_CONVALIDACION_LICENCIA { get; set; }

        [DataMember]
        public bool FLG_SIN_RESTRICCION { get; set; }

        [DataMember]
        [Display(Name = "Nro. Licencia Extranjera")]
        public string NRO_LICENCIA_EXTRANJERA { get; set; }

        [DataMember]
        [Display(Name = "Nro. Legajo")]
        public string NRO_LEGAJO { get; set; }

        [DataMember]
        [Display(Name = "Acc Extranjera")]
        public int ID_ACC_EXTRANJERA { get; set; }

        [DataMember]
        public bool FLG_SUSPENCION { get; set; }
             

        [DataMember]
        public string MOTIVO_SUSPENCION { get; set; }

        [DataMember]
        [Display(Name = "Histórico")]
        public bool FLG_HISTORICO { get; set; }

        [DataMember]
        [Display(Name = "Autorización")]
        public bool FLG_AUTORIZACION { get; set; }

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
        public int ID_EMISION_CARD { get; set; }

        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [Display(Name = "Revocación y/o Suspensión")]
        public bool FLG_REVOCACION { get; set; }
    }
}


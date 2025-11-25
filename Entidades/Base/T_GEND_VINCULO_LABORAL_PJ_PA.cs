using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_VINCULO_LABORAL_PJ_PA : BEPaginacion
    {
        [DataMember]
        public int ID_VINCULO_LABORAL_PJ_PA { get; set; }

        [DataMember]
        [Display(Name = "Seleccione una Empresa")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Seleccione el Tipo de Función")]
        public int ID_TIPO_FUNCION { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Inicio")]
        public DateTime? FECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Contrato Indeterminado")]
        public bool FLG_CONTRATO_INDETERMINADO { get; set; } 

        [DataMember]
        [Display(Name = "Fecha de Termino")]
        public DateTime? FECHA_TERMINO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Contrato")]
        public DateTime? FECHA_CONTRATO { get; set; }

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
        public int ID_CONTACTO { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Aprobado")]
        public bool FLG_APROBADO { get; set; }

        [DataMember]
        public bool FLG_TERMINADO { get; set; }

        public string FICHA { get; set; }

        public string TOMO { get; set; }

        public string TIPO_LICENCIA { get; set; }

        public bool FLG_EXTRANET { get; set; }
    }
}

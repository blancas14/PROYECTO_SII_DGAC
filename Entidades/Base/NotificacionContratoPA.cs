using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class NotificacionContratoPA
    {
        public int ID_VINCULO_LABORAL_PJ_PA { get; set; }

        public int ID_PERSONA_JURIDICA { get; set; }

        public int ID_PERSONAL_AERONAUTICO { get; set; }

        public int ID_TIPO_FUNCION { get; set; }

        [Required(ErrorMessage = "Debe ingresar una fecha de inicio valida")]
        public DateTime? FECHA_INICIO { get; set; }

        [Required(ErrorMessage = "Debe ingresar una fecha de termino valida")]
        public DateTime? FECHA_TERMINO { get; set; }

        public DateTime FECHA_CONTRATO { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public DateTime FEC_ACT { get; set; }

        public bool FLG_ESTADO { get; set; }

        public int ID_CONTACTO { get; set; }

        public int ID_LICENCIA { get; set; }

        public string OBSERVACION { get; set; }

        public bool FLG_APROBADO { get; set; }

        public bool FLG_TERMINADO { get; set; }

        public T_GENM_CONTACTO oPRESENTANTE_LEGAL { get; set; }

        public T_GENM_PERSONAL_AERONAUTICO oCONTRATADO { get; set; }

        public T_GENM_LICENCIA oLICENCIA { get; set; }

        [Required]
        public string XID_CONTACTO { get; set; }

        [Required]
        public string XID_PERSONA_JURIDICA { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una licencia")]
        public string XID_LICENCIA { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de funcion")]
        public string XID_TIPO_FUNCION { get; set; }

        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [Required(ErrorMessage = "Debe ingresar el numero de ficha")]
        public string FICHA { get; set; }

        public string TOMO { get; set; }
    }
}

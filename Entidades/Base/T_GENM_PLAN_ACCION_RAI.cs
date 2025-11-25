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
    public partial class T_GENM_PLAN_ACCION_RAI :BEPaginacion
    {
        [DataMember]
        public int ID_PLAN_ACCION_RAI { get; set; }

        [DataMember]
        public int ID_NOTIFICACION_RAI { get; set; }

        [DataMember]
        public int IDENTIFICADOR { get; set; }

        [DataMember]
        public int REVISION { get; set; }

        [DataMember]
        public int ID_PERSONA_JRUIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "Fecha Plan Acción")]
        public DateTime? FECHA_PLAN_ACCION { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string NORMA_AFECTADA { get; set; }

        [DataMember]
        public byte[] FIRMA { get; set; }

        [DataMember]
        public string PERSONA { get; set; }

        [DataMember]
        public string FLG_ACTIVO { get; set; }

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

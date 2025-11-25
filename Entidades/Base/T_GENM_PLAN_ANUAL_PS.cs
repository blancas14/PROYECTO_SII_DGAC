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
    public partial class T_GENM_PLAN_ANUAL_PS : BEPaginacion
    {
        [DataMember]
        public int ID_PLAN_ANUAL_PS { get; set; }

        [DataMember]
        public int ID_PLAN_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        [Display(Name = "Año")]
        public int ID_ANO { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_ESTADO_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public bool FLG_PLANIFICADO { get; set; }

        [DataMember]
        public bool FLG_CUMPLIDO { get; set; }
        
        [DataMember]
        [Display(Name = "Tipo Prueba")]
        public int ID_TIPO_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_PLAN_ANUAL_REPROGRAMADO { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }
        
        [DataMember]
        [Display(Name = "Activo?")]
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

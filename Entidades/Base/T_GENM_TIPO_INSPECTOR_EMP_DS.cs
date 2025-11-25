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
    public partial class T_GENM_TIPO_INSPECTOR_EMP_DS : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_INSPECTOR_EMP { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_TIPO_INSPECTOR_DS { get; set; }
        [DataMember]
        public int ID_INSPECTOR { get; set; }
        [DataMember]
        public int ID_MES { get; set; }
        [DataMember]
        public DateTime FECHA_INICIO { get; set; }
        [DataMember]
        public DateTime FECHA_FIN { get; set; }
        [DataMember]
        public DateTime FECHA_ASIGNACION { get; set; }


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
        public bool FLG_RESPONSABLE { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECTOR { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_MED_X_TIPO_CENTRO_MED : BEPaginacion
    {
        [DataMember]
        public int ID_MED_X_TIPO_CENTRO_MED { get; set; }
        [DataMember]
        public int ID_MEDICO { get; set; }
        [DataMember]
        public int ID_TIPO_CENTRO_MEDICO { get; set; }
        [DataMember]
        public int ID_TIPO_MEDICO { get; set; }
        [DataMember]
        public int ID_MEDICO_EVALUADOR { get; set; }
        [DataMember]
        [Display(Name = "Rango")]
        public string RANGO { get; set; }
        [DataMember]
        [Display(Name = "Fecha de inicio")]
        public string FECHA_INICIO_VIGENCIA { get; set; }
        [DataMember]
        [Display(Name = "Fecha de termino")]
        public string FECHA_FIN_VIGENCIA { get; set; }
        [DataMember]
        [Display(Name = "Resolución")]
        public string RESOLUCION { get; set; }
        [DataMember]
        [Display(Name = "Código CMP")]
        public string CODIGO { get; set; }
        [DataMember]
        public int ID_USUARIO_SIIDGAC { get; set; }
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

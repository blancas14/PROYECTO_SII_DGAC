using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_MED_X_TIPO_CENTRO_MED
    {
        public T_GEND_MED_X_TIPO_CENTRO_MED() { }
        [DataMember]
        public string XID_MED_X_TIPO_CENTRO_MED { get; set; }
        [DataMember]
        [Display(Name = "Nombre")]
        public string XID_MEDICO { get; set; }
        [DataMember]
        [Display(Name = "Centro medico")]
        public string XID_TIPO_CENTRO_MEDICO { get; set; }
        [DataMember]
        [Display(Name = "Tipo Médico")]
        public string XID_TIPO_MEDICO { get; set; }
        [DataMember]
        string XID_MEDICO_EVALUADOR { get; set; }
        [DataMember]
        public string NOMBRE_MEDICO { get; set; }
        [DataMember]
        public string NOMBRE_CENTRO_MEDICO { get; set; }
        [DataMember]
        public string TIPO_MEDICO { get; set; }
        [DataMember]
        public string ESPECIALIDAD { get; set; }
        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }           
        [DataMember]
        public byte[] FIRMA { get; set; }
        [DataMember]
        [Display(Name = "Nombre de Usuario")]
        public string XID_USUARIO_SIIDGAC { get; set; }
        [DataMember]
        public string USUARIO_SIIDGAC { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_CENTRO_MEDICO> l_MAE_TIPO_CENTRO_MEDICO { get; set; }
        [DataMember]
        public List<T_MAE_MEDICO> l_MAE_MEDICO { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_MEDICO> l_MAE_TIPO_MEDICO { get; set; }
        [DataMember]
        public List<T_GENM_USUARIO> l_GENM_USUARIO { get; set; }
    }
}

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
    public partial class T_GENM_DATOS_LICENCIA_NO
    {
        [DataMember]
        public int ID_DATOS_LICENCIA_NO { get; set; }

        [DataMember]
        public int ID_DATOS_BASICO_NO { get; set; }
                
        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Nro. Licencia")]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        [Display(Name = "Nombre")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Display(Name = "Apellido Paterno")]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [Display(Name = "Apellido Materno")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]        
        public string DESC_TIPO_LICENCIA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }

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
        public int ID_TIPO_BUSQUEDA { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

    }
}

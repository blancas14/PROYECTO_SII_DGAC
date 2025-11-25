using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PLAN_PRUEBA_SEGURIDAD
    {
        public T_GENM_PLAN_PRUEBA_SEGURIDAD() { }

        [DataMember]
        public string XID_PLAN_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public string DESCRIPCION_ANO { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }
        
        [DataMember]
        public List<T_GENM_PLAN_ANUAL_PS> l_T_Plan_Anual_PS { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public List<T_GENM_CIUDAD> l_T_Genm_Ciudad { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_T_Genm_Giro { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_PRUEBA_SEGURIDAD> l_T_Mae_Tipo_Prueba { get; set; }
               
                
    }
}

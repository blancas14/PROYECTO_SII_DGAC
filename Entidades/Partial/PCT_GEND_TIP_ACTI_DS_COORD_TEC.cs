using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TIP_ACTI_DS_COORD_TEC
    {
        public T_GEND_TIP_ACTI_DS_COORD_TEC() { }

        [DataMember]
        public string XTIP_ACTI_DS_COORD_TEC { get; set; }

        [DataMember]
        public string XCOORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XTIPO_ACTIVIDAD_DS { get; set; }
        
        [DataMember]
        public string XDESCOORDTECNICA { get; set; }

        [DataMember]
        public string XDESTIPOACTIVIDADDS { get; set; }

        

        public List<T_GENM_COORDINACION_TECNICA> l_T_Genm_Coordinacion_Tecnica { get; set; }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS { get; set; }
    }
}

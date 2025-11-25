using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_OPERACIONALES_PA
    {
        public T_GENM_DATOS_OPERACIONALES_PA() { }

        [DataMember]
        public string XDATOS_OPERACIONALES_PA { get; set; }       
        [DataMember]
        public string XAERONAVE_PA { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_CAP_CARGA { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_CAP_CARGA_BO { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_CAP_VOL_BO { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_HORAS_VUELO { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_CONS_COMB { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_TECHO_MAX { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_TECHO_CRU { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_VEL_MAX { get; set; }
        [DataMember]
        public string XUNIDAD_MEDIDA_VEL_CRU { get; set; }
    }
}

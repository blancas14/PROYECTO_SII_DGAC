using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_COMISION_OSOA
    {
        public T_GENM_COMISION_OSOA() { }

        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public int ID_MESES { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_DEPARTAMENTO { get; set; }

        [DataMember]
        public string XID_PROVINCIA { get; set; }

        [DataMember]
        public string XID_DISTRITO { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]        
        public List<T_GENM_INSPECTOR> l_T_Genm_Inspector { get; set; }

        [DataMember]
        public List<T_MAE_TURNO_OSOA> l_T_Mae_Turno_Osoa { get; set; }

        [DataMember]
        public List<T_GENM_DEPARTAMENTO> l_T_Genm_Departamento { get; set; }

        [DataMember]
        public List<T_GENM_PROVINCIA> l_T_Genm_Provincia { get; set; }

        [DataMember]
        public List<T_GENM_DISTRITO> l_T_Genm_Distrito { get; set; }

    }
}

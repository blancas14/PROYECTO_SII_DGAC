using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PLAN_MEDICO
    {
        public T_GENM_PLAN_MEDICO() { }

        [DataMember]
        public string XID_PLAN_MEDICO { get; set; }

        [DataMember]
        public string DESCRIPCION_ANO { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_ESTADO_PLAN_MEDICO { get; set; }
        

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public List<T_GENM_PLAN_MEDICO> l_T_Plan_Medico { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_T_Genm_Giro { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_INSPECCION_MEDICO> l_T_Mae_Tipo_Inspeccion_Medico { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_PLAN_MEDICO> l_T_Mae_Estado_Plan_Medico { get; set; }

        [DataMember]
        public string XFECHA_LIMITE_MODIFICACION { get; set; }

        [DataMember]
        public List<BEPlanMeses> l_BE_Plan_Meses { get; set; }

        [DataMember]
        public List<T_GENM_INSPECCION_MEDICO> l_T_Genm_Inspeccion_Medico { get; set; }

    }
}

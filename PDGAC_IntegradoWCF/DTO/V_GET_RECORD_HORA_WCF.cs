using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Policy;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_RECORD_HORA_WCF
    {
        [DataMember]
        public List<V_GET_TOTAL_HORA_WCF> List_Hora_Acumulado_Ano_Previo { get; set; }

        [DataMember]
        public List<V_GET_HORA_WCF> List_Hora_Acumulado_Presente_Ano { get; set; }

        [DataMember]
        public List<V_GET_TOTAL_HORA_WCF> List_Hora_Totales_Generales { get; set; }
    }
}
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class T_GENM_RECORD_HORA
    {
        public T_GENM_RECORD_HORA()
        {
            List_Hora_Acumulado_Ano_Previo = new List<T_GENM_RECORD_HORA>();
            List_Hora_Acumulado_Presente_Ano = new List<T_GENM_RECORD_HORA>();
            List_Hora_Totales_Generales = new List<T_GENM_RECORD_HORA>();
        }

        [DataMember]
        public string XID_HORA { get; set; }

        [DataMember]
        [DataColumn("COD.", Order = 1)]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        [DataColumn("PERSONAL AERONÁUTICO", Order = 2)]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        [DataColumn("FECHA REGISTRO", Order = 3)]
        public string FEC_REGIS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE_MODELO { get; set; }

        [DataMember]
        [DataColumn("TIPO DE AERONAVE", Order = 4)]
        public string DESC_TIPO_AERONAVE_MODELO { get; set; }

        [DataMember]
        public string XID_TIPO_TRIPULACION { get; set; }

        [DataMember]
        [DataColumn("FUNCIÓN", Order = 5)]
        public string DESC_TIPO_TRIPULACION { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        [DataColumn("# HORAS", Order = 6)]
        public string HORAS { get; set; }

        [DataMember]
        [DataColumn("IFR", Order = 7)]
        public string IFR { get; set; }

        [DataMember]
        [DataColumn("NOCTURNO", Order = 8)]
        public string NOCTURNO { get; set; }

        [DataMember]
        [DataColumn("DIURNO", Order = 9)]
        public string DIURNO { get; set; }

        [DataMember]
        [DataColumn("INSTRUCTOR", Order = 10)]
        public string INSTRUCTOR { get; set; }

        [DataMember]
        [DataColumn("INTERNACIONAL", Order = 11)]
        public string INTERNAC { get; set; }

        [DataMember]
        [DataColumn("REFORZADAS", Order = 12)]
        public string REFORZADA { get; set; }

        [DataMember]
        public string ACUMULADO_MES { get; set; }

        [DataMember]
        public string ACUMULADO_ANO { get; set; }

        [DataMember]
        public string H_MAS_R { get; set; }

        [DataMember]
        [DataColumn("TOTAL", Order = 13)]
        public string TOTAL { get; set; }

        [DataMember]
        public string FUNCION { get; set; }

        public List<T_GENM_RECORD_HORA> List_Hora_Acumulado_Ano_Previo { get; set; }

        public List<T_GENM_RECORD_HORA> List_Hora_Acumulado_Presente_Ano { get; set; }

        public List<T_GENM_RECORD_HORA> List_Hora_Totales_Generales { get; set; }
    }
}

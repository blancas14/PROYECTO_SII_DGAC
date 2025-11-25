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
    public class BEReporteSucesoCIAA
    {
        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_MAE_FASE_VUELO_SUCESO> l_T_Mae_Fase_Vuelo_Suceso { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_OPERACION_SUCESO> l_T_Mae_Tipo_Operacion_Suceso { get; set; }

        [DataMember]
        public List<string> l_Tipo_Operacion_Cantidad { get; set; }

        [DataMember]
        public List<T_MAE_CLASIFICACION_SUCESO> l_T_Mae_Clasificacion_Suceso { get; set; }

        [DataMember]
        public List<T_GENM_DEPARTAMENTO> l_T_Genm_Departamento { get; set; }

        [DataMember]
        public List<T_MAE_CATEGORIA_SUCESO> l_T_Mae_Categoria_Suceso { get; set; }

        [DataMember]
        public List<T_GENM_MAPA_PERU> l_T_Genm_Mapa_Peru { get; set; }

        [DataMember]
        public List<T_GENM_MAPA_PERU> l_T_Genm_Mapa_Peru_Accidente { get; set; }

        [DataMember]
        public List<string> l_Peso_Aeronave_Ciaa { get; set; }

        [DataMember]
        public List<string> l_Peso_Aeronave_Cantidad { get; set; }

        [DataMember]
        public List<string> l_Categoria_Suceso { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string DESC_CATEGORIA_SUCESO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string TOTAL_FATALIDADES { get; set; }

        [DataMember]
        public string TOTAL_ACCIDENTES { get; set; }

        [DataMember]
        public string ACCIDENTE_FATAL { get; set; }

        [DataMember]
        public string MAPA_GRAFICO_1 { get; set; }

        [DataMember]
        public string MAPA_GRAFICO_3 { get; set; }

        [DataMember]
        public string DESC_FASE_VUELO { get; set; }

        [DataMember]
        public string TOTAL_FASE_VUELO { get; set; }

        [DataMember]
        public string DESC_PESO_AERONAVE { get; set; }

        [DataMember]
        public string TOTAL_PESO_AERONAVE { get; set; }

        [DataMember]
        public string DESC_TIPO_OPERACION { get; set; }

        [DataMember]
        public string TOTAL_TIPO_OPERACION { get; set; }

        [DataMember]
        public List<T_MAE_ANO> lista_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public List<T_MAE_ANO> lista_T_Mae_Ano_Accidente { get; set; }

        [DataMember]
        public List<T_MAE_MES> lista_T_Mae_Mes_Accidente { get; set; }

        [DataMember]
        public List<T_MAE_FASE_VUELO_SUCESO> lista_T_Mae_Fase_Vuelo_Suceso { get; set; }

        [DataMember]
        public List<T_GENM_SUCESO_AEREO> lista_T_Genm_Suceso_Aereo { get; set; }

        [DataMember]
        public List<T_GENM_SUCESO_AEREO> lista_T_Genm_Suceso_Accidente { get; set; }

        [DataMember]
        public string AGRUPAR_FASE_VUELO { get; set; }

        [DataMember]
        public string AGRUPAR_PESO_AERONAVE { get; set; }

        [DataMember]
        public string AGRUPAR_TIPO_OPERACION { get; set; }

        [DataMember]
        public string AGRUPAR_ACCIDENTE { get; set; }

        [DataMember]
        public string AGRUPAR_MES_ACCIDENTE { get; set; }

        [DataMember]
        public string AGRUPAR_CAT_ACCIDENTE { get; set; }

        [DataMember]
        public string AGRUPAR_CAT_ACCIDENTE_02 { get; set; }

        [DataMember]
        public string AGRUPAR_CAT_ACCIDENTE_03 { get; set; }

        [DataMember]
        public List<T_MAE_CLASIFICACION_SUCESO> l_T_Mae_Clasificacion_Mes { get; set; }

        [DataMember]
        public List<string> lista_Categoria_2 { get; set; }

        [DataMember]
        public string Desc_Categoria_2 { get; set; }

        [DataMember]
        public List<string> lista_Categoria_3 { get; set; }

        [DataMember]
        public string Desc_Categoria_3 { get; set; }


    }
}

using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GEND_INDICADOR_ANIO_RBS_LN
    {
        public T_GEND_INDICADOR_ANIO_RBS prd_get_indicador_rbs(string Id_Vigilancia_RBS, int Id_Indicador_RBS)
        {
            return new T_GEND_INDICADOR_ANIO_RBS_DA().prd_get_indicador_rbs(Id_Vigilancia_RBS, Id_Indicador_RBS);
        }
        public Dictionary<string, object> prd_insertar_indicador_rbs(T_GENM_RESULT_INDICADOR_RBS o_GENM_RESULT_INDICADOR_RBS, XElement xEleResultadoIndicador, XElement xEleIndicador)
        {
            return new T_GEND_INDICADOR_ANIO_RBS_DA().prd_insertar_indicador_rbs(o_GENM_RESULT_INDICADOR_RBS, xEleResultadoIndicador, xEleIndicador);
        }
        public T_GEND_INDICADOR_ANIO_RBS prd_grafico_indicador_rbs(string Id_Vigilancia_RBS, int Id_Indicador_RBS)
        {
            return new T_GEND_INDICADOR_ANIO_RBS_DA().prd_grafico_indicador_rbs(Id_Vigilancia_RBS, Id_Indicador_RBS);
        }
    }
}

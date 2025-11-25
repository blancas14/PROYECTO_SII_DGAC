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
    public class T_GENM_MATRIZ_RBS_LN
    {
        public T_GENM_MATRIZ_RBS prd_get_datos_matriz(string Id_Vigilancia_RBS)
        {
            return new T_GENM_MATRIZ_RBS_DA().prd_get_datos_matriz(Id_Vigilancia_RBS);
        }
        public bool prd_insertar_resultado_matriz(T_GENM_MATRIZ_RBS o_Matriz)
        {
            return new T_GENM_MATRIZ_RBS_DA().prd_insertar_resultado_matriz(o_Matriz);
        }
    }
}

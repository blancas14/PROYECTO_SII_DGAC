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
    public class T_GEND_REGISTRO_SINOV_LN
    {
        public Dictionary<string, object> prd_inserta_data_sinov(T_GEND_REGISTRO_SINOV o_Datos)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_inserta_data_sinov(o_Datos);
        }
        public T_GENM_SINOV_DGAC prd_select_data_sinov(T_GENM_SINOV_DGAC o_Datos)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_select_data_sinov(o_Datos);
        }
        public T_GEND_REGISTRO_SINOV prd_get_data_total_sinov(int Id_Sinov)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_get_data_total_sinov(Id_Sinov);
        }
        public List<T_GEND_REGISTRO_SINOV> prd_get_observacion_sinov(int Id_Codigo)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_get_observacion_sinov(Id_Codigo);
        }
        public List<T_GENM_SINOV_DGAC> prd_lista_data_sinov()
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_lista_data_sinov();
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_inspector_sinov(int Id_CT)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_get_inspector_sinov(Id_CT);
        }
        public Dictionary<string, object> prd_derivar_data_sinov(T_GEND_REGISTRO_SINOV o_Datos)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_derivar_data_sinov(o_Datos);
        }
        public Dictionary<string, object> prd_finalizar_data_sinov(T_GEND_REGISTRO_SINOV o_Datos)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_finalizar_data_sinov(o_Datos);
        }
        public int prd_get_usuario_sinov(T_GENM_SINOV_DGAC o_Datos)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_get_usuario_sinov(o_Datos);
        }
        public bool prd_actualiza_recepcion_sinov(T_GENM_SINOV_DGAC o_Datos)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_actualiza_recepcion_sinov(o_Datos);
        }
        public T_GENM_SINOV_DGAC prd_get_data_sinov(T_GENM_SINOV_DGAC o_Datos)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_get_data_sinov(o_Datos);
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_otro_inspector_sinov(int Id_CT)
        {
            return new T_GEND_REGISTRO_SINOV_DA().prd_get_otro_inspector_sinov(Id_CT);
        }
    }
}

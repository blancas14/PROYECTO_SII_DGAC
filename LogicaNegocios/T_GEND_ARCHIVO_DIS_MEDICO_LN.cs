using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_DIS_MEDICO_LN
    {
        public List<T_GEND_ARCHIVO_DIS_MEDICO> prd_sel_files_discr(T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo_Discrepancia_DS)
        {
            return new T_GEND_ARCHIVO_DIS_MEDICO_DA().prd_sel_files_discr(o_T_Gend_Archivo_Discrepancia_DS);
        }
        public Dictionary<string, object> prd_insert_file_discr(T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo_Discrepancia_DS)
        {
            return new T_GEND_ARCHIVO_DIS_MEDICO_DA().prd_insert_file_discr(o_T_Gend_Archivo_Discrepancia_DS);
        }
        public Dictionary<string, object> prd_act_file_discr(T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo_Discrepancia_DS)
        {
            return new T_GEND_ARCHIVO_DIS_MEDICO_DA().prd_act_file_discr(o_T_Gend_Archivo_Discrepancia_DS);
        }
        public T_GEND_ARCHIVO_DIS_MEDICO prd_det_archivo_discrepancia(string Id_Archivo)
        {
            return new T_GEND_ARCHIVO_DIS_MEDICO_DA().prd_det_archivo_discrepancia(Id_Archivo);
        }
        public Dictionary<string, object> prd_delete_file_discrepancia(string Id_Archivo_Discrepancia)
        {
            return new T_GEND_ARCHIVO_DIS_MEDICO_DA().prd_delete_file_discrepancia(Id_Archivo_Discrepancia);
        }
    }
}

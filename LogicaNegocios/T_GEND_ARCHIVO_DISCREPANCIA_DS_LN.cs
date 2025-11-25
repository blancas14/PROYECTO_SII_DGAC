using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_DISCREPANCIA_DS_LN
    {
        public List<T_GEND_ARCHIVO_DISCREPANCIA_DS> prd_sel_files_discr(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia_DS)
        {
            return new T_GEND_ARCHIVO_DISCREPANCIA_DS_DA().prd_sel_files_discr(o_T_Gend_Archivo_Discrepancia_DS);
        }
        public Dictionary<string, object> prd_insert_file_discr(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia_DS)
        {
            return new T_GEND_ARCHIVO_DISCREPANCIA_DS_DA().prd_insert_file_discr(o_T_Gend_Archivo_Discrepancia_DS);
        }
        public Dictionary<string, object> prd_act_file_discr(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia_DS)
        {
            return new T_GEND_ARCHIVO_DISCREPANCIA_DS_DA().prd_act_file_discr(o_T_Gend_Archivo_Discrepancia_DS);
        }
        public Dictionary<string, object> prd_del_file_discr(string Id_Archivo_Discrepancia)
        {
            return new T_GEND_ARCHIVO_DISCREPANCIA_DS_DA().prd_del_file_discr(Id_Archivo_Discrepancia);
        }
        public T_GEND_ARCHIVO_DISCREPANCIA_DS prd_det_files(string Id_Archivo)
        {
            return new T_GEND_ARCHIVO_DISCREPANCIA_DS_DA().prd_det_files(Id_Archivo);
        }
        public List<T_GEND_ARCHIVO_DISCREPANCIA_DS> prd_sel_files_adjuntos(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_GEND_ARCHIVO_DISCREPANCIA)
        {
            return new T_GEND_ARCHIVO_DISCREPANCIA_DS_DA().prd_sel_files_adjuntos(o_T_GEND_ARCHIVO_DISCREPANCIA);
        }
    }
}

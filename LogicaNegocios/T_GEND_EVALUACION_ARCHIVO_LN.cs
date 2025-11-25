using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_EVALUACION_ARCHIVO_LN
    {
        public Dictionary<string, object> prd_inserta_file_eval(T_GEND_EVALUACION_ARCHIVO o_T_Gend_Archivo_IDS)
        {
            return new T_GEND_EVALUACION_ARCHIVO_DA().prd_inserta_file_eval(o_T_Gend_Archivo_IDS);
        }
        public T_GEND_EVALUACION_ARCHIVO prd_det_files_evaluacion(string Index)
        {
            return new T_GEND_EVALUACION_ARCHIVO_DA().prd_det_files_evaluacion(Index);
        }
        public List<string> prd_listar_archivos_ide(int Id_Evaluacion)
        {
            return new T_GEND_EVALUACION_ARCHIVO_DA().prd_listar_archivos_ide(Id_Evaluacion);
        }
        public Dictionary<string, object> prd_update_file_eval(T_GEND_EVALUACION_ARCHIVO o_T_Gend_Archivo_IDS)
        {
            return new T_GEND_EVALUACION_ARCHIVO_DA().prd_update_file_eval(o_T_Gend_Archivo_IDS);
        }
        public Dictionary<string, object> prd_delete_file_eval(T_GEND_EVALUACION_ARCHIVO o_T_Gend_Archivo_IDS)
        {
            return new T_GEND_EVALUACION_ARCHIVO_DA().prd_delete_file_eval(o_T_Gend_Archivo_IDS);
        }
    }
}

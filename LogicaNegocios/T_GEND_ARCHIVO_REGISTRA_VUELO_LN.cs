using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_REGISTRA_VUELO_LN
    {
        public List<T_GEND_ARCHIVO_REGISTRA_VUELO> prd_sel_files_registra_vuelo(string objArchivoRegistraVuelo)
        {
            return new T_GEND_ARCHIVO_REGISTRA_VUELO_DA().prd_sel_files_registra_vuelo(objArchivoRegistraVuelo);
        }
        public Dictionary<string, object> prd_insert_file_reg_vuelo(T_GEND_ARCHIVO_REGISTRA_VUELO o_T_Gend_Archivo_Registra_Vuelo)
        {
            return new T_GEND_ARCHIVO_REGISTRA_VUELO_DA().prd_insert_file_reg_vuelo(o_T_Gend_Archivo_Registra_Vuelo);
        }
        public Dictionary<string, object> prd_actualiza_file_reg_vuelo(T_GEND_ARCHIVO_REGISTRA_VUELO o_T_Gend_Archivo_Registra_Vuelo)
        {
            return new T_GEND_ARCHIVO_REGISTRA_VUELO_DA().prd_actualiza_file_reg_vuelo(o_T_Gend_Archivo_Registra_Vuelo);
        }
        public Dictionary<string, object> prd_del_file_reg_vuelo(string Id_Archivo_Registra_Vuelo)
        {
            return new T_GEND_ARCHIVO_REGISTRA_VUELO_DA().prd_del_file_reg_vuelo(Id_Archivo_Registra_Vuelo);
        }
        public T_GEND_ARCHIVO_REGISTRA_VUELO prd_det_archivo_reg_vuelo(string Id_Archivo)
        {
            return new T_GEND_ARCHIVO_REGISTRA_VUELO_DA().prd_det_archivo_reg_vuelo(Id_Archivo);
        }
    }
}

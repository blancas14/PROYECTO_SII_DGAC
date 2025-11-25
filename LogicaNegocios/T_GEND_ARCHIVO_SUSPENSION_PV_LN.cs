using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_SUSPENSION_PV_LN
    {
        public Dictionary<string, object> prd_insert_file_susp_pv(T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo_Suspension_PV)
        {
            return new T_GEND_ARCHIVO_SUSPENSION_PV_DA().prd_insert_file_susp_pv(o_T_Gend_Archivo_Suspension_PV);
        }
        public Dictionary<string, object> prd_act_file_susp_pv(T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo_Suspension_PV)
        {
            return new T_GEND_ARCHIVO_SUSPENSION_PV_DA().prd_act_file_susp_pv(o_T_Gend_Archivo_Suspension_PV);
        }
        public List<T_GEND_ARCHIVO_SUSPENSION_PV> prd_sel_files_susp(T_GEND_ARCHIVO_SUSPENSION_PV o_T_Gend_Archivo_Suspension_DS)
        {
            return new T_GEND_ARCHIVO_SUSPENSION_PV_DA().prd_sel_files_susp(o_T_Gend_Archivo_Suspension_DS);
        }
        public Dictionary<string, object> prd_del_file_suspension(string Id_Archivo_Suspension)
        {
            return new T_GEND_ARCHIVO_SUSPENSION_PV_DA().prd_del_file_suspension(Id_Archivo_Suspension);
        }
        public T_GEND_ARCHIVO_SUSPENSION_PV prd_det_archivo_suspension_pv(string Id_Archivo)
        {
            return new T_GEND_ARCHIVO_SUSPENSION_PV_DA().prd_det_archivo_suspension_pv(Id_Archivo);
        }

    }
}

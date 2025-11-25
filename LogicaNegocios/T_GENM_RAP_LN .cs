using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RAP_LN
    {
        public List<T_GENM_RAP> prd_select_rap(string rap)
        {
            return new T_GENM_RAP_DA().prd_select_rap(rap);
        }

        public List<T_GENM_RAP> prd_select_all_rap_pa()
        {
            return new T_GENM_RAP_DA().prd_select_all_rap_pa();
        }

        public List<T_GENM_RAP> prd_pagina_rap(string DESCRIPCION)
        {
            return new T_GENM_RAP_DA().prd_pagina_rap(DESCRIPCION);
        }

        public T_GENM_RAP prd_get_rap(int ID_RAP)
        {
            return new T_GENM_RAP_DA().prd_get_rap(ID_RAP);
        }

        public Dictionary<string, object> prd_create_rap(T_GENM_RAP o_Rap)
        {
            return new T_GENM_RAP_DA().prd_create_rap(o_Rap);
        }

        public Dictionary<string, object> prd_update_rap(T_GENM_RAP o_Rap)
        {
            return new T_GENM_RAP_DA().prd_update_rap(o_Rap);
        }

        public List<int> prd_select_giro_x_rap(int ID_RAP)
        {
            return new T_GENM_RAP_DA().prd_select_giro_x_rap(ID_RAP);
        }
        public List<T_GENM_RAP> prd_sel_gir_rap_cert(string Id_Giro)
        {
            return new T_GENM_RAP_DA().prd_sel_gir_rap_cert(Id_Giro);
        }

        public List<T_GENM_RAP> PRD_RAP_AERONAVE_PA(string In_Id_Anio, string In_Id_Mes)
        {
            return new T_GENM_RAP_DA().PRD_RAP_AERONAVE_PA(In_Id_Anio, In_Id_Mes);
        }
    }
}

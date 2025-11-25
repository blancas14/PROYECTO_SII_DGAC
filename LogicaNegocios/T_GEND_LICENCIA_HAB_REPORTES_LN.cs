using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_LICENCIA_HAB_REPORTES_LN
    {
        public List<T_MAE_TIPO_AERONAVE_MODELO> prd_select_unidad_medida(int ID_EMPRESA)
        {
            return new T_GEND_LICENCIA_HAB_REPORTES_DA().prd_select_tipo_aeronave_modelo(ID_EMPRESA);
        }
        
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_select_habilitacion_lic(int ID_EMPRESA)
        {
            return new T_GEND_LICENCIA_HAB_REPORTES_DA().prd_select_habilitacion_lic(ID_EMPRESA);
        }

        public List<T_MAE_TIPO_FUNCION> prd_select_tipo_funcion(int ID_EMPRESA)
        {
            return new T_GEND_LICENCIA_HAB_REPORTES_DA().prd_select_tipo_funcion(ID_EMPRESA);
        }

        public DataTable prd_Select_Vinculo_Laboral()
        {
            return new T_GEND_LICENCIA_HAB_REPORTES_DA().prd_Select_Vinculo_Laboral();
        }

        public DataTable prd_Select_Vin_Lab_Habilita()
        {
            return new T_GEND_LICENCIA_HAB_REPORTES_DA().prd_Select_Vin_Lab_Habilita();
        }
    }
}

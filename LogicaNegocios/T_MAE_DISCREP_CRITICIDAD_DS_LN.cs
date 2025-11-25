using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_DISCREP_CRITICIDAD_DS_LN
    {
        public List<T_MAE_DISCREP_CRITICIDAD_DS> prd_sel_discep_criticidad(string COORD_TEC)
        {
            return new T_MAE_DISCREP_CRITICIDAD_DS_DA().prd_sel_discep_criticidad(COORD_TEC);
        }
        public List<T_MAE_DISCREP_CRITICIDAD_DS> prd_sel_discrep_criticidad_ds()
        {
            return new T_MAE_DISCREP_CRITICIDAD_DS_DA().prd_sel_discrep_criticidad_ds();
        }
    }
}

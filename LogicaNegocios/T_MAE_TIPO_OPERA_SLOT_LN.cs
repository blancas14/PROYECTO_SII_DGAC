using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_OPERA_SLOT_LN
    {
        public List<T_MAE_TIPO_OPERA_SLOT> prd_select_tipo_opera_slot()
        {
            return new T_MAE_TIPO_OPERA_SLOT_DA().prd_select_tipo_opera_slot();
        }
        public List<T_MAE_TIPO_OPERA_SLOT> prd_get_tipo_opera_discusion(int Id_Temporada, int Id_Empresa, int Id_Aerodromo_Origen)
        {
            return new T_MAE_TIPO_OPERA_SLOT_DA().prd_get_tipo_opera_discusion(Id_Temporada, Id_Empresa, Id_Aerodromo_Origen);
        }
        public List<T_MAE_TIPO_OPERA_SLOT> prd_get_tipo_opera_asig_slot(int Id_Temporada, int Id_Empresa, int Id_Aerodromo_Origen)
        {
            return new T_MAE_TIPO_OPERA_SLOT_DA().prd_get_tipo_opera_asig_slot(Id_Temporada, Id_Empresa, Id_Aerodromo_Origen);
        }
    }
}

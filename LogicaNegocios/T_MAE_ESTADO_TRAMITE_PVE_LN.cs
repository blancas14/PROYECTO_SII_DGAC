using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_TRAMITE_PVE_LN
    {
        public List<T_MAE_ESTADO_TRAMITE_PVE> prd_Select_Estado_Tramite_Pve()
        {
            return new T_MAE_ESTADO_TRAMITE_PVE_DA().prd_Select_Estado_Tramite_Pve();
        }
    }
}

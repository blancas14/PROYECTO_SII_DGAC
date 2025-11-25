using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TRAMITE_INSPECTOR_CARD_LN
    {
        public List<T_MAE_TRAMITE_INSPECTOR_CARD> prd_Select_Tramite_Inspector_Card()
        {
            return new T_MAE_TRAMITE_INSPECTOR_CARD_DA().prd_Select_Tramite_Inspector_Card();
        }
    }
}

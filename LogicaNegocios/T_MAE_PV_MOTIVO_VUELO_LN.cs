using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_PV_MOTIVO_VUELO_LN
    {
        public List<T_MAE_PV_MOTIVO_VUELO> Prd_Pagina_Motivo_Vuelo(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_PV_MOTIVO_VUELO_DA().Prd_Pagina_Motivo_Vuelo(descripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_PV_MOTIVO_VUELO> Prd_Select_Motivo_Vuelo()
        {
            return new T_MAE_PV_MOTIVO_VUELO_DA().Prd_Select_Motivo_Vuelo();
        }
        public T_MAE_PV_MOTIVO_VUELO Prd_Detalle_Motivo_Vuelo(T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO)
        {
            return new T_MAE_PV_MOTIVO_VUELO_DA().Prd_Detalle_Motivo_Vuelo(o_MAE_PV_MOTIVO_VUELO);
        }
        public Dictionary<string, object> Prd_Insertar_Motivo_Vuelo(T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO)
        {
            return new T_MAE_PV_MOTIVO_VUELO_DA().Prd_Insertar_Motivo_Vuelo(o_MAE_PV_MOTIVO_VUELO);
        }
        public Dictionary<string, object> Prd_Actualizar_Motivo_Vuelo(T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELOT)
        {
            return new T_MAE_PV_MOTIVO_VUELO_DA().Prd_Actualizar_Motivo_Vuelo(o_MAE_PV_MOTIVO_VUELOT);
        }
    }
}

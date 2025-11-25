using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_PV_AREA_EVALUACION_LN
    {
        public List<T_MAE_PV_AREA_EVALUACION> Prd_Pagina_Area_Evaluacion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_PV_AREA_EVALUACION_DA().Prd_Pagina_Area_Evaluacion(descripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_PV_AREA_EVALUACION> Prd_Select_Area_Evaluacion()
        {
            return new T_MAE_PV_AREA_EVALUACION_DA().Prd_Select_Area_Evaluacion();
        }
        public T_MAE_PV_AREA_EVALUACION Prd_Detalle_Area_Evaluacion(T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION)
        {
            return new T_MAE_PV_AREA_EVALUACION_DA().Prd_Detalle_Area_Evaluacion(o_MAE_PV_AREA_EVALUACION);
        }
        public Dictionary<string, object> Prd_Insertar_Area_Evaluacion(T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION)
        {
            return new T_MAE_PV_AREA_EVALUACION_DA().Prd_Insertar_Area_Evaluacion(o_MAE_PV_AREA_EVALUACION);
        }
        public Dictionary<string, object> Prd_Actualiza_Area_Evaluacion(T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION)
        {
            return new T_MAE_PV_AREA_EVALUACION_DA().Prd_Actualiza_Area_Evaluacion(o_MAE_PV_AREA_EVALUACION);
        }
    }
}

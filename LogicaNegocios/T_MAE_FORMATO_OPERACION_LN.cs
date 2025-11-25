using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_FORMATO_OPERACION_LN
    {
        public List<T_MAE_FORMATO_OPERACION> PRD_PAG_FORMATO_OPERA_DRP(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_FORMATO_OPERACION_DA().PRD_PAG_FORMATO_OPERA_DRP(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_FORMATO_OPERACION PRD_MSELECT_FORMATO_OPERA_DRP(string XID_FORMATO_OPERACION)
        {
            return new T_MAE_FORMATO_OPERACION_DA().PRD_MSELECT_FORMATO_OPERA_DRP(XID_FORMATO_OPERACION);
        }
        public List<T_MAE_FORMATO_OPERACION> prd_get_tipo_operacion(int Id_Tipo_Ambito, string Id_Ano)
        {
            return new T_MAE_FORMATO_OPERACION_DA().prd_get_tipo_operacion(Id_Tipo_Ambito, Id_Ano);
        }
        
    }
}

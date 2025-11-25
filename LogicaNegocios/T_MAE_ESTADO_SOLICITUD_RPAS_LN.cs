using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_SOLICITUD_RPAS_LN
    {
        public List<T_MAE_ESTADO_SOLICITUD_RPAS> PRD_PAG_ESTADO_RPAS(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESTADO_SOLICITUD_RPAS_DA().PRD_PAG_ESTADO_RPAS(descripcion, NumPag, CantRegxPag);
        }
        public Dictionary<string,object> prd_actualiza_estado(T_MAE_ESTADO_SOLICITUD_RPAS objEstado)
        {
            return new T_MAE_ESTADO_SOLICITUD_RPAS_DA().prd_actualiza_estado(objEstado);
        }
    }
}

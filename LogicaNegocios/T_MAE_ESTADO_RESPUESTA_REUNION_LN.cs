using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_RESPUESTA_REUNION_LN
    {
        public List<T_MAE_ESTADO_RESPUESTA_REUNION> prd_sel_pag_EstadoRespuesta(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESTADO_RESPUESTA_REUNION_DA().prd_sel_pag_EstadoRespuesta(descripcion, NumPag, CantRegxPag);
        }
    }
}

using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_REGISTRO_SERVICIO_LN
    {
        public List<T_MAE_TIPO_REGISTRO_SERVICIO> PRD_PAGINA_TIPO_REG_SERVICIO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_REGISTRO_SERVICIO_DA().PRD_PAGINA_TIPO_REG_SERVICIO(descripcion, NumPag, CantRegxPag);
        }
    }
}

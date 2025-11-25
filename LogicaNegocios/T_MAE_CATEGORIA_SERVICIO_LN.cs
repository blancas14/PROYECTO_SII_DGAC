using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CATEGORIA_SERVICIO_LN
    {
        public List<T_MAE_CATEGORIA_SERVICIO> PRD_PAGINA_CATEGORIA_SERVICO(string DESCRIPCION, int IntPag, int CantPag)
        {
            return new T_MAE_CATEGORIA_SERVICIO_DA().PRD_PAGINA_CATEGORIA_SERVICO(DESCRIPCION, IntPag, CantPag);
        }
    }
}

using Entidades;
using AccesoDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_SOLICITANTE_LN
    {
        public List<T_MAE_TIPO_SOLICITANTE> prd_sel_pag_TIpo_Solicitante(string descripcion, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_SOLICITANTE_DA().prd_sel_pag_Tipo_solicitante(descripcion, NumPag, CantRegxPag);
        }
    }
}

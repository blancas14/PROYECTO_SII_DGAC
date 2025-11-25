using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PERMISO_AMBITO_AUT_LN
    {
        public List<T_GENM_PERMISO_AMBITO_AUT> PRD_PAG_TIPO_PERMISO_AMBITO(string XID_TIPO_AMBITO, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PERMISO_AMBITO_AUT_DA().PRD_PAG_TIPO_PERMISO_AMBITO(XID_TIPO_AMBITO, NumPag, CantRegxPag);
        }
        public List<T_MAE_PV_TIPO_AMBITO> PRD_LISTA_AMBITO_AUT(string DESCRIPCION)
        {
            return new T_GENM_PERMISO_AMBITO_AUT_DA().PRD_LISTA_AMBITO_AUT(DESCRIPCION);
        }
    }
}

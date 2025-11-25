using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PV_PERMISO_AMBITO_LN
    {
        public List<T_GENM_PV_PERMISO_AMBITO> Prd_Pagina_Permiso_Ambito(string cbxAmbito, string cbxAutorizacion, int NumPag, int CantRegxPagina)
        {
            return new T_GENM_PV_PERMISO_AMBITO_DA().Prd_Pagina_Permiso_Ambito(cbxAmbito, cbxAutorizacion, NumPag, CantRegxPagina);
        }
        public List<T_GENM_PV_PERMISO_AMBITO> Prd_Select_Permiso_Ambito(string XID_PV_TIPO_AMBITO, string Flg_Considerar_Todos = "0")
        {
            return new T_GENM_PV_PERMISO_AMBITO_DA().Prd_Select_Permiso_Ambito(XID_PV_TIPO_AMBITO, Flg_Considerar_Todos);
        }
        public T_GENM_PV_PERMISO_AMBITO Prd_Detalle_Permiso_Ambito(T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO)
        {
            return new T_GENM_PV_PERMISO_AMBITO_DA().Prd_Detalle_Permiso_Ambito(o_GENM_PV_PERMISO_AMBITO);
        }
        public Dictionary<string, object> Prd_Inserta_Permiso_Ambito(T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO)
        {
            return new T_GENM_PV_PERMISO_AMBITO_DA().Prd_Inserta_Permiso_Ambito(o_GENM_PV_PERMISO_AMBITO);
        }
        public Dictionary<string, object> Prd_Actualiza_Permiso_Ambito(T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO)
        {
            return new T_GENM_PV_PERMISO_AMBITO_DA().Prd_Actualiza_Permiso_Ambito(o_GENM_PV_PERMISO_AMBITO);
        }
    }
}

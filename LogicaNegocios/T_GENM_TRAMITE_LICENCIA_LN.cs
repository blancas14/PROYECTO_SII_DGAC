using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TRAMITE_LICENCIA_LN
    {
        public List<T_GENM_TRAMITE_LICENCIA> prd_Search_Tramite_Licencia(T_GENM_TRAMITE_LICENCIA p_Genm_Tramite_Licencia, int NumPag, int CantRegxPag)
        {
            return new T_GENM_TRAMITE_LICENCIA_DA().prd_Search_Tramite_Licencia(p_Genm_Tramite_Licencia, NumPag, CantRegxPag);
        }

        public T_GENM_TRAMITE_LICENCIA prd_Get_Tramite_Licencia(string XID_CATEGORIA_PVE)
        {
            return new T_GENM_TRAMITE_LICENCIA_DA().prd_Get_Tramite_Licencia(XID_CATEGORIA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Tramite_Licencia(T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia)
        {
            return new T_GENM_TRAMITE_LICENCIA_DA().prd_Insert_Tramite_Licencia(o_Genm_Tramite_Licencia);
        }

        public Dictionary<string, object> prd_Update_Tramite_Licencia(T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia)
        {
            return new T_GENM_TRAMITE_LICENCIA_DA().prd_Update_Tramite_Licencia(o_Genm_Tramite_Licencia);
        }

        public List<T_GENM_PERSONAL_AERONAUTICO> prd_Select_Personal_Aeronautico(string NOMBRE_COMPLETO)
        {
            return new T_GENM_TRAMITE_LICENCIA_DA().prd_Select_Personal_Aeronautico(NOMBRE_COMPLETO);
        }
    }
}

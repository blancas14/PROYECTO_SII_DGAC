using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_INSPECTOR_DGAC_LN
    {
        public List<T_GENM_INSPECTOR_DGAC> prd_Search_Inspector_DGAC(T_GENM_INSPECTOR_DGAC p_Genm_Inspector_DGAC, int NumPag, int CantRegxPag)
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Search_Inspector_DGAC(p_Genm_Inspector_DGAC, NumPag, CantRegxPag);
        }

        public T_GENM_INSPECTOR_DGAC prd_Get_Inspector_DGAC(string XID_INSPECTOR_DGAC)
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Get_Inspector_DGAC(XID_INSPECTOR_DGAC);
        }

        public Dictionary<string, object> prd_Insert_Inspector_Card(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Insert_Inspector_Card(o_Gend_Inspector_Card);
        }

        public T_GEND_INSPECTOR_CARD prd_Get_Inspector_Card_X_Codigo(string XCOD_INSPECTOR_CARD)
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Get_Inspector_Card_X_Codigo(XCOD_INSPECTOR_CARD);
        }

        public Dictionary<string, object> prd_Insert_Inspector_DGAC(T_GENM_INSPECTOR_DGAC o_Genm_Inspector_DGAC)
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Insert_Inspector_DGAC(o_Genm_Inspector_DGAC);
        }

        public Dictionary<string, object> prd_Update_Inspector_DGAC(T_GENM_INSPECTOR_DGAC o_Genm_Inspector_DGAC)
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Update_Inspector_DGAC(o_Genm_Inspector_DGAC);
        }

        #region EXTRAS
        public int prd_Get_Cod_Inspector_Card()
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Get_Cod_Inspector_Card();
        }
        
        public T_GENM_FIRMA_LIC prd_Get_Firma_DG()
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Get_Firma_DG();
        }

        public T_GENM_FIRMA_LIC prd_Get_Firma_CPO()
        {
            return new T_GENM_INSPECTOR_DGAC_DA().prd_Get_Firma_CPO();
        }
        #endregion
    }
}

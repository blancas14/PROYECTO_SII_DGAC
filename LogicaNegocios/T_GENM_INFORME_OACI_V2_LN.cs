using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_INFORME_OACI_V2_LN
    {
        public List<T_GENM_INFORME_OACI> prd_Search_Informe_Oaci(T_GENM_INFORME_OACI o_Genm_Informe_Oaci, int NumPag, int CantRegxPag)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Search_Informe_Oaci(o_Genm_Informe_Oaci, NumPag, CantRegxPag);
        }

        public List<T_GENM_INFORME_OACI> prd_Search_Informe_Oaci_USER(T_GENM_INFORME_OACI p_Genm_Informe_Oaci, int NumPag, int CantRegxPag)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Search_Informe_Oaci_USER(p_Genm_Informe_Oaci, NumPag, CantRegxPag);
        }

        public T_GENM_INFORME_OACI prd_Get_Informe_Oaci(string XID_INFORME_OACI)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Get_Informe_Oaci(XID_INFORME_OACI);
        }

        public Dictionary<string, object> prd_Insert_Informe_Oaci(T_GENM_INFORME_OACI o_Mae_Informe_Oaci)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Insert_Informe_Oaci(o_Mae_Informe_Oaci);
        }

        public Dictionary<string, object> prd_Update_Informe_Oaci(T_GENM_INFORME_OACI o_Mae_Informe_Oaci)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Update_Informe_Oaci(o_Mae_Informe_Oaci);
        }

        public List<T_GENM_DIRECCION_MTC> prd_Select_Direccion_Mtc()
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Select_Direccion_Mtc();
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_Select_Coordinacion_Tecnica(string XID_DIRECCION_MTC)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Select_Coordinacion_Tecnica(XID_DIRECCION_MTC);
        }

        public T_GENM_INFORME_OACI prd_Find_Informe_Oaci(string XID_TRABAJADOR, string XFECHA_INFORME_INICIO)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Find_Informe_Oaci(XID_TRABAJADOR, XFECHA_INFORME_INICIO);
        }

        public List<T_TEMP_INFORME_OACI> prd_Report_Informe_Oaci(T_GENM_INFORME_OACI p_Genm_Informe_Oaci)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Report_Informe_Oaci(p_Genm_Informe_Oaci);
        }

        public Dictionary<string, object> prd_Enable_Informe_Oaci(T_GENM_INFORME_OACI o_Mae_Informe_Oaci)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Enable_Informe_Oaci(o_Mae_Informe_Oaci);
        }

        public List<T_GENM_INFORME_OACI> prd_Search_Informe_Oaci_CT(T_GENM_INFORME_OACI p_Genm_Informe_Oaci, int NumPag, int CantRegxPag)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Search_Informe_Oaci_CT(p_Genm_Informe_Oaci, NumPag, CantRegxPag);
        }

        public List<T_GENM_INFORME_OACI> prd_Search_Informe_Oaci_DL(T_GENM_INFORME_OACI p_Genm_Informe_Oaci, int NumPag, int CantRegxPag)
        {
            return new T_GENM_INFORME_OACI_V2_DA().prd_Search_Informe_Oaci_DL(p_Genm_Informe_Oaci, NumPag, CantRegxPag);
        }
    }
}

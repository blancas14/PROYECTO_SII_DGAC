using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_FDP_LN
    {
        public List<T_GENM_FDP> prd_sel_pag_fdp(int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_FDP_DA().prd_sel_pag_fdp(NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_fdp(T_GENM_FDP o_FDP, XElement xDatosFdp)
        {
            return new T_GENM_FDP_DA().prd_inserta_fdp(o_FDP, xDatosFdp);
        }
        public List<T_GENM_DATOS_FDP> prd_lista_datos_fdp(string Id_Fdp, string Descripcion, string Flg_Conforme, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_FDP_DA().prd_lista_datos_fdp(Id_Fdp, Descripcion, Flg_Conforme, NumPag, CantRegxPag);
        }
        public T_GENM_FDP prd_detalle_fdp(int Index)
        {
            return new T_GENM_FDP_DA().prd_detalle_fdp(Index);
        }

        public List<T_GENM_FDP> prd_lista_fdp(int Index)
        {
            return new T_GENM_FDP_DA().prd_lista_fdp(Index);
        }

        public Dictionary<string, object> prd_inserta_fdp_final(T_GENM_DATOS_FDP objT_GENM_DATOS_FDP, XElement xDatosFdp)
        {
            return new T_GENM_FDP_DA().prd_inserta_fdp_final(objT_GENM_DATOS_FDP, xDatosFdp);
        }
        public Dictionary<string, object> prd_excluir_fdp_final(T_GENM_DATOS_FDP objT_GENM_DATOS_FDP)
        {
            return new T_GENM_FDP_DA().prd_excluir_fdp_final(objT_GENM_DATOS_FDP);
        }
        public List<T_GENM_DATOS_FDP> prd_rpt_fdp(string Id_Fdp)
        {
            return new T_GENM_FDP_DA().prd_rpt_fdp(Id_Fdp);
        }
        public List<T_GENM_DATOS_FDP> prd_lista_corregido_fdp(string Id_Fdp, string Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_FDP_DA().prd_lista_corregido_fdp(Id_Fdp, Descripcion, NumPag, CantRegxPag);
        }
    }
}

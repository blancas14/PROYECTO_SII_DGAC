using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_METRICA_LN
    {
        public Dictionary<string, object> prd_inserta_metrica(T_GENM_METRICA o_Metrica)
        {
            return new T_GENM_METRICA_DA().prd_inserta_metrica(o_Metrica);
        }
        public List<T_GENM_METRICA> prd_rpt_metrica(string fec_inicio, string fec_fin)
        {
            return new T_GENM_METRICA_DA().prd_rpt_metrica(fec_inicio, fec_fin);
        }
        public List<T_GENM_METRICA> prd_rpt_metrica_filtro(string fec_inicio, string fec_fin, bool In_Flg, string Id_Usuario)
        {
            return new T_GENM_METRICA_DA().prd_rpt_metrica_filtro(fec_inicio, fec_fin, In_Flg, Id_Usuario);
        }
    }
}

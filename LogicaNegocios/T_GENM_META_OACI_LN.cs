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
    public class T_GENM_META_OACI_LN
    {
        public Dictionary<string, object> prd_inserta_meta(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_META_OACI_DA().prd_inserta_meta(o_Informe);
        }
        public List<T_GENM_META_OACI> prd_sel_meta_oaci(string Index)
        {
            return new T_GENM_META_OACI_DA().prd_sel_meta_oaci(Index);
        }
        public T_GENM_META_OACI prd_get_meta_oaci(string Index)
        {
            return new T_GENM_META_OACI_DA().prd_get_meta_oaci(Index);
        }
        public Dictionary<string, object> prd_update_meta(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_META_OACI_DA().prd_update_meta(o_Informe);
        }
        public Dictionary<string, object> prd_inserta_meta_ct(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_META_OACI_DA().prd_inserta_meta_ct(o_Informe);
        }
        public Dictionary<string, object> prd_delete_meta(T_GENM_META_OACI o_Meta)
        {
            return new T_GENM_META_OACI_DA().prd_delete_meta(o_Meta);
        }
        public Dictionary<string, object> prd_asigna_meta(T_GENM_INFORME_OACI o_Informe, XElement xEleTrabajador)
        {
            return new T_GENM_META_OACI_DA().prd_asigna_meta(o_Informe, xEleTrabajador);
        }
        public Dictionary<string, object> prd_update_meta_resp(T_GENM_INFORME_OACI o_Informe, XElement xEleTrabajador)
        {
            return new T_GENM_META_OACI_DA().prd_update_meta_resp(o_Informe, xEleTrabajador);
        }
        public Dictionary<string, object> prd_update_before_meta(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_META_OACI_DA().prd_update_before_meta(o_Informe);
        }
        public Dictionary<string, object> prd_update_after_meta(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_META_OACI_DA().prd_update_after_meta(o_Informe);
        }
        public Dictionary<string, object> prd_update_meta_new(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_META_OACI_DA().prd_update_meta_new(o_Informe);
        }
    }
}

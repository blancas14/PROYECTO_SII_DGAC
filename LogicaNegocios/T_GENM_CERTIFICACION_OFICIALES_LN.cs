using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_CERTIFICACION_OFICIALES_LN
    {
        public List<T_GENM_CERTIFICACION_OFICIALES> prd_search_certificacion_oficiales(T_GENM_CERTIFICACION_OFICIALES p_Genm_Certificacion_Oficiales, int NumPag, int CantRegxPag)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_search_certificacion_oficiales(p_Genm_Certificacion_Oficiales, NumPag, CantRegxPag);
        }

        public T_GENM_CERTIFICACION_OFICIALES prd_get_certificacion_oficiales(string XID_CERTIFICACION_OFICIALES, string XID_PERSONA_JURIDICA)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_get_certificacion_oficiales(XID_CERTIFICACION_OFICIALES, XID_PERSONA_JURIDICA);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica()
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_select_persona_juridica();
        }

        public Dictionary<string, object> prd_insert_certificacion_oficiales(T_GENM_CERTIFICACION_OFICIALES oGenmCertificacionOficiales)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_insert_certificacion_oficiales(oGenmCertificacionOficiales);
        }

        public Dictionary<string, object> prd_update_certificacion_oficiales(T_GENM_CERTIFICACION_OFICIALES oGenmCertificacionOficiales)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_update_certificacion_oficiales(oGenmCertificacionOficiales);
        }

        public Dictionary<string, object> prd_Save_Certificacion_Oficiales(T_GENM_CERTIFICACION_OFICIALES oGenmCertificacionOficiales)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_Save_Certificacion_Oficiales(oGenmCertificacionOficiales);
        }

        public Dictionary<string, object> prd_Delete_Certificacion_Oficiales(T_GENM_CERTIFICACION_OFICIALES oGenmCertificacionOficiales)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_Delete_Certificacion_Oficiales(oGenmCertificacionOficiales);
        }

        public T_GENM_CERTIFICACION_OFICIALES prd_get_certi_ofi_x_codigo(string COD_CERTIFICACION_OFICIALES)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_get_certi_ofi_x_codigo(COD_CERTIFICACION_OFICIALES);
        }

        public List<T_GENM_CIUDAD> prd_select_ciudad_aerodromo()
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_select_ciudad_aerodromo();
        }

        public List<BETreeView> prd_Search_Repo_Certi_Ofi(T_AUX_REPO_CERTI_OFI p_Aux_Repo_Certi_Ofi)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_Search_Repo_Certi_Ofi(p_Aux_Repo_Certi_Ofi);
        }

        public List<T_GENM_CERTIFICACION_OFICIALES> prd_Zip_Repo_Certi_Ofi(T_GENM_CERTIFICACION_OFICIALES p_Genm_Certificacion_Oficiales)
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_Zip_Repo_Certi_Ofi(p_Genm_Certificacion_Oficiales);
        }

        public dynamic prd_Select_Ano()
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_Select_Ano();
        }

        public dynamic prd_Select_Mes()
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_Select_Mes();
        }

        public dynamic prd_Select_Ciudad_Certi_Ofi()
        {
            return new T_GENM_CERTIFICACION_OFICIALES_DA().prd_Select_Ciudad_Certi_Ofi();
        }
    }
}

using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_LISTA_VERIFICACION_DSA_LN
    {
        public Dictionary<string, object> prd_inserta_lista_verificacion(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_inserta_lista_verificacion(o_ListaVerificacion);
        }

        public Dictionary<string, object> prd_update_lista_verificacion(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_update_lista_verificacion(o_ListaVerificacion);
        }

        public List<T_GENM_LISTA_VERIFICACION_DSA> prd_pag_lista_verificacion(string DESCRIPCION, int In_Id_CT, int page = 1, int pageSize = 10)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_pag_lista_verificacion(DESCRIPCION, In_Id_CT, page, pageSize);
        }

        public T_GENM_LISTA_VERIFICACION_DSA prd_detalle_lista_verifica(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion, int Id_Coordinacion_Tecnica)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_detalle_lista_verifica(o_ListaVerificacion, Id_Coordinacion_Tecnica);
        }

        public T_GENM_LISTA_VERIFICACION_DSA prd_get_lista_verifica(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_get_lista_verifica(o_ListaVerificacion);
        }

        public List<T_GENM_LISTA_VERIFICACION_DSA> prd_get_lista_verifica_ide(int In_Id_Tipo_Actividad, int In_Id_CT)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_get_lista_verifica_ide(In_Id_Tipo_Actividad, In_Id_CT);
        }
        public Dictionary<string, object> prd_inserta_rev_lista_veri(T_GENM_LISTA_VERIFICACION_DSA o_ListaVerificacion)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_inserta_rev_lista_veri(o_ListaVerificacion);
        }

        public List<T_GENM_LISTA_VERIFICACION_DSA> prd_search_revision_lv_dsa(string XID_LISTA_VERIFICACION_DSA, int NumPag, int CantRegxPag)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_search_revision_lv_dsa(XID_LISTA_VERIFICACION_DSA, NumPag, CantRegxPag);
        }

        public List<T_GENM_LISTA_VERIFICACION_DSA> prd_master_revision_lv_dsa(string XID_COORDINACION_TECNICA)
        {
            return new T_GENM_LISTA_VERIFICACION_DSA_DA().prd_master_revision_lv_dsa(XID_COORDINACION_TECNICA);
        }
    }
}

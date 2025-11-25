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
    public class T_GENM_INSPECCION_LISTA_DSA_LN
    {
        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lista_verifica(T_GENM_INSPECCION_LISTA_DSA o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_datos_lista_verifica(o_ListaVerificacion);
        }
        public Dictionary<string, object> prd_insertar_list_verifica(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_insertar_list_verifica(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }

        public Dictionary<string, object> prd_actualiza_list_verifica(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_actualiza_list_verifica(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }
        public List<T_GENM_INSPECCION_LISTA_DSA> prd_get_lista_dsa_x_rpt(string In_Inspeccion_Lista)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_lista_dsa_x_rpt(In_Inspeccion_Lista);
        }
        public T_GENM_INSPECCION_LISTA_DSA prd_get_list_ver_no_prog(T_GENM_INSPECCION_LISTA_DSA o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_list_ver_no_prog(o_ListaVerificacion);
        }
        public Dictionary<string, object> prd_inserta_list_veri_no_prog(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_inserta_list_veri_no_prog(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }
        public T_GENM_INSPECCION_LISTA_DSA prd_rpt_inspeccion_lista_dsa(int In_Anio, string In_CT, string In_Inspector)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_rpt_inspeccion_lista_dsa(In_Anio, In_CT, In_Inspector);
        }
        public List<T_GENM_INSPECCION_LISTA_DSA> prd_select_prueba()
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_select_prueba();
        }
        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lista_sms(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_datos_lista_sms(o_InspeccionLista);
        }

        public Dictionary<string, object> prd_insertar_lista_sms(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleRepresentante, XElement xEleContenido, XElement xEleItemContenedor, XElement xEleTipoOrientacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_insertar_lista_sms(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleRepresentante, xEleContenido, xEleItemContenedor, xEleTipoOrientacion);
        }

        public Dictionary<string, object> prd_actualiza_lista_sms(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleRepresentante, XElement xEleContenido, XElement xEleItemContenedor, XElement xEleTipoOrientacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_actualiza_lista_sms(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleRepresentante, xEleContenido, xEleItemContenedor, xEleTipoOrientacion);
        }
        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lv_nav(T_GENM_INSPECCION_LISTA_DSA o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_datos_lv_nav(o_ListaVerificacion);
        }
        public Dictionary<string, object> prd_insertar_list_verifica_nav(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xElePersonal, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_insertar_list_verifica_nav(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xElePersonal, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }
        public Dictionary<string, object> prd_update_list_verifica_nav(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xElePersonal, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_update_list_verifica_nav(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xElePersonal, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }
        public T_GENM_INSPECCION_LISTA_DSA prd_get_lv_no_prog_nav(T_GENM_INSPECCION_LISTA_DSA o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_lv_no_prog_nav(o_ListaVerificacion);
        }
        public Dictionary<string, object> prd_inserta_lv_no_prog_nav(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xElePersonal, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_inserta_lv_no_prog_nav(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xElePersonal, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }
        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lv_aga(T_GENM_INSPECCION_LISTA_DSA o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_datos_lv_aga(o_ListaVerificacion);
        }
        public Dictionary<string, object> prd_insertar_list_verifica_aga(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_insertar_list_verifica_aga(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }
        public Dictionary<string, object> prd_update_list_verifica_aga(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_update_list_verifica_aga(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }
        public T_GENM_INSPECCION_LISTA_DSA prd_get_lv_ver_no_prog_aga(T_GENM_INSPECCION_LISTA_DSA o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_lv_ver_no_prog_aga(o_ListaVerificacion);
        }
        public Dictionary<string, object> prd_inserta_lv_no_prog_aga(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_inserta_lv_no_prog_aga(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
        }
        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lista_rbs(T_GENM_INSPECCION_LISTA_DSA o_ListaVerificacion)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_get_datos_lista_rbs(o_ListaVerificacion);
        }
        public Dictionary<string, object> prd_insertar_list_rbs(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor, XElement xEleEstadoReq, XElement xEleImpleIdr)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_insertar_list_rbs(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor, xEleEstadoReq, xEleImpleIdr);
        }

        public Dictionary<string, object> prd_actualiza_list_rbs(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor, XElement xEleEstadoReq, XElement xEleImpleIdr)
        {
            return new T_GENM_INSPECCION_LISTA_DSA_DA().prd_actualiza_list_rbs(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor, xEleEstadoReq, xEleImpleIdr);
        }
    }
}

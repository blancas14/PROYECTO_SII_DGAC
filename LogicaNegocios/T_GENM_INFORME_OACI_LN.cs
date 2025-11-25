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
    public class T_GENM_INFORME_OACI_LN
    {
        public T_GENM_INFORME_OACI prd_get_informe_oaci(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_INFORME_OACI_DA().prd_get_informe_oaci(o_Informe);
        }
        public Dictionary<string, object> prd_insertar_informe(T_GENM_INFORME_OACI o_Informe, XElement xEleActividad)
        {
            return new T_GENM_INFORME_OACI_DA().prd_insertar_informe(o_Informe, xEleActividad);
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe(int Id_Persona_Juridica, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_INFORME_OACI_DA().prd_pag_informe(Id_Persona_Juridica, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe_user(string NOMBRE_COMPLETO, int Id_Persona_Natural, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_INFORME_OACI_DA().prd_pag_informe_user(NOMBRE_COMPLETO, Id_Persona_Natural, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe_dl_ct(string NOMBRE_COMPLETO, int Id_Persona_Natural, int Id_Direccion, int Id_Coordinacion, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_INFORME_OACI_DA().prd_pag_informe_dl_ct(NOMBRE_COMPLETO, Id_Persona_Natural, Id_Direccion, Id_Coordinacion, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public Dictionary<string, object> prd_update_informe(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_INFORME_OACI_DA().prd_update_informe(o_Informe);
        }
        public T_GENM_INFORME_OACI prd_rpt_informe_oaci(string Id_Informe_Oaci)
        {
            return new T_GENM_INFORME_OACI_DA().prd_rpt_informe_oaci(Id_Informe_Oaci);
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe_admin(string NOMBRE_COMPLETO, int Id_Persona_Natural, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10, string Id_Direccion = "", string Id_CT = "")
        {
            return new T_GENM_INFORME_OACI_DA().prd_pag_informe_admin(NOMBRE_COMPLETO, Id_Persona_Natural, str_fec_ini, str_fec_fin, page, pageSize, Id_Direccion, Id_CT);
        }
        public Dictionary<string, object> prd_habilitar_informe(T_GENM_INFORME_OACI o_Informe)
        {
            return new T_GENM_INFORME_OACI_DA().prd_habilitar_informe(o_Informe);
        }
        public List<T_GENM_TRABAJADOR> prd_lista_personal(string In_Criterio, int Id_Persona)
        {
            return new T_GENM_INFORME_OACI_DA().prd_lista_personal(In_Criterio, Id_Persona);
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe_dl(string NOMBRE_COMPLETO, int Id_Persona_Natural, string In_CT, int Id_Direccion, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_INFORME_OACI_DA().prd_pag_informe_dl(NOMBRE_COMPLETO, Id_Persona_Natural, In_CT, Id_Direccion, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public List<T_GENM_INFORME_OACI> prd_rpt_informe_oaci_dl(string NOMBRE_COMPLETO, string Id_Persona_Natural, string Id_Direccion, string Id_CT, string str_fec_ini, string str_fec_fin)
        {
            return new T_GENM_INFORME_OACI_DA().prd_rpt_informe_oaci_dl(NOMBRE_COMPLETO, Id_Persona_Natural, Id_Direccion, Id_CT, str_fec_ini, str_fec_fin);
        }
        public List<T_GENM_TRABAJADOR> prd_search_personal(string In_Criterio)
        {
            return new T_GENM_INFORME_OACI_DA().prd_search_personal(In_Criterio);
        }
        public T_GENM_TRABAJADOR prd_lista_user_correo(int Id_Persona_Natural, string Id_Anio, int Id_CT, int Id_Direccion)
        {
            return new T_GENM_INFORME_OACI_DA().prd_lista_user_correo(Id_Persona_Natural, Id_Anio, Id_CT, Id_Direccion);
        }
        public List<T_GENM_TRABAJADOR> prd_lista_persona_ct(int Id_Persona)
        {
            return new T_GENM_INFORME_OACI_DA().prd_lista_persona_ct(Id_Persona);
        }
        public List<T_GENM_TRABAJADOR> prd_lista_persona_dl(int Id_Persona)
        {
            return new T_GENM_INFORME_OACI_DA().prd_lista_persona_dl(Id_Persona);
        }
        public T_GENM_INFORME_OACI prd_rpt_informe_admin(string NOMBRE_COMPLETO, string Id_Direccion, string Id_CT, string str_fec_ini, string str_fec_fin)
        {
            return new T_GENM_INFORME_OACI_DA().prd_rpt_informe_admin(NOMBRE_COMPLETO, Id_Direccion, Id_CT, str_fec_ini, str_fec_fin);
        }
    }
}

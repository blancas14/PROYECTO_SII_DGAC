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
    public class T_GENM_VUELO_PERTUBADOR_LN
    {
        public T_GENM_VUELO_PERTUBADOR prd_get_vuelo_pertubador(string Index)
        {
            return new T_GENM_VUELO_PERTUBADOR_DA().prd_get_vuelo_pertubador(Index);
        }
        public Dictionary<string, object> prd_insertar_vuelo(T_GENM_VUELO_PERTUBADOR o_Vuelo, XElement xElePasajero, XElement xEleTipificacion, XElement xEleAccion)
        {
            return new T_GENM_VUELO_PERTUBADOR_DA().prd_insertar_vuelo(o_Vuelo, xElePasajero, xEleTipificacion, xEleAccion);
        }
        public Dictionary<string, object> prd_update_vuelo(T_GENM_VUELO_PERTUBADOR o_Vuelo, XElement xElePasajero, XElement xEleTipificacion, XElement xEleAccion)
        {
            return new T_GENM_VUELO_PERTUBADOR_DA().prd_update_vuelo(o_Vuelo, xElePasajero, xEleTipificacion, xEleAccion);
        }
        public List<T_GENM_VUELO_PERTUBADOR> prd_pag_vuelo(int Id_Persona_Juridica, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_VUELO_PERTUBADOR_DA().prd_pag_vuelo(Id_Persona_Juridica, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public List<T_GENM_VUELO_PERTUBADOR> prd_rpt_vuelo(int Id_Persona_Juridica, string str_fec_ini, string str_fec_fin)
        {
            return new T_GENM_VUELO_PERTUBADOR_DA().prd_rpt_vuelo(Id_Persona_Juridica, str_fec_ini, str_fec_fin);
        }
        public T_GENM_VUELO_PERTUBADOR prd_rpt_vuelos(string Index)
        {
            return new T_GENM_VUELO_PERTUBADOR_DA().prd_rpt_vuelos(Index);
        }
        public List<T_GENM_VUELO_PERTUBADOR> prd_get_pdf_vuelo(string Id_Persona_Juridica, int Id_Ano, int Id_Mes_Inicio, int Id_Mes_Fin)
        {
            return new T_GENM_VUELO_PERTUBADOR_DA().prd_get_pdf_vuelo(Id_Persona_Juridica, Id_Ano, Id_Mes_Inicio, Id_Mes_Fin);

        }
    }
}
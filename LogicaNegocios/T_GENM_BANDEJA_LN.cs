using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_BANDEJA_LN
    {
        public Dictionary<string, object> prd_inserta_paso_uno_bandeja(T_GENM_BANDEJA o_TGENM_BANDEJA)
        {
            return new T_GENM_BANDEJA_DA().prd_inserta_paso_uno_bandeja(o_TGENM_BANDEJA);
        }
        public Dictionary<string, object> prd_inserta_paso_uno_bandeja_PADM(T_GENM_BANDEJA o_TGENM_BANDEJA)
        {
            return new T_GENM_BANDEJA_DA().prd_inserta_paso_uno_bandeja_PADM(o_TGENM_BANDEJA);
        }
        public List<T_GENM_BANDEJA> prd_select_bandeja(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio)
        {
            return new T_GENM_BANDEJA_DA().prd_select_bandeja(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio);
        }

        public List<T_GENM_BANDEJA> prd_select_aero_emp_certi(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio)
        {
            return new T_GENM_BANDEJA_DA().prd_select_aero_emp_certi(txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio);
        }
        public List<T_GENM_BANDEJA> prd_select_bandeja_empresa(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave)
        {
            return new T_GENM_BANDEJA_DA().prd_select_bandeja_empresa(txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Estado_Aeronave);
        }
        public List<T_GENM_BANDEJA> prd_select_bandeja_emp_comp(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave)
        {
            return new T_GENM_BANDEJA_DA().prd_select_bandeja_emp_comp(txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Estado_Aeronave);
        }
        public T_GENM_BANDEJA prd_select_bandeja_juridica(T_GENM_BANDEJA o_T_GENM_BANDEJA)
        {
            return new T_GENM_BANDEJA_DA().prd_select_bandeja_juridica(o_T_GENM_BANDEJA);
        }
        public List<T_GENM_BANDEJA> prd_select_registro_pa(string rdbEnvio)
        {
            return new T_GENM_BANDEJA_DA().prd_select_registro_pa(rdbEnvio);
        }
        public List<T_GENM_BANDEJA> prd_select_asig_inspector(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Tipo_Asignacion)
        {
            return new T_GENM_BANDEJA_DA().prd_select_asig_inspector(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Tipo_Asignacion);
        }
        public List<T_GENM_BANDEJA> prd_select_informacion_ct()
        {
            return new T_GENM_BANDEJA_DA().prd_select_informacion_ct();
        }
        public List<T_GENM_BANDEJA> prd_alerta_informacion_ct()
        {
            return new T_GENM_BANDEJA_DA().prd_alerta_informacion_ct();
        }

        public List<T_GENM_BANDEJA> prd_select_bandeja_empresa_i(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_DA().prd_select_bandeja_empresa_i(txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Estado_Aeronave, NumPag, CantRegxPag);
        }

        public List<T_GENM_BANDEJA> prd_select_bandeja_empresas(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_DA().prd_select_bandeja_empresas(txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Estado_Aeronave, NumPag, CantRegxPag);
        }

        public List<T_GENM_BANDEJA> prd_select_asigna_inspectores(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Tipo_Asignacion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_DA().prd_select_asigna_inspectores(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Tipo_Asignacion, NumPag, CantRegxPag);
        }

        public List<T_GENM_BANDEJA> prd_sel_aero_emp_certificado(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_DA().prd_sel_aero_emp_certificado(txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Estado_Aeronave, NumPag, CantRegxPag);
        }

        public List<T_GENM_BANDEJA> prd_sel_aero_emp_padm(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_DA().prd_sel_aero_emp_padm(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Estado_Aeronave, NumPag, CantRegxPag);
        }

        public List<T_GENM_BANDEJA> prd_select_bandeja_general(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_DA().prd_select_bandeja_general(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, NumPag, CantRegxPag);
        }

        public List<T_GENM_BANDEJA> prd_sel_per_juri_razon_social(string XPERSONA_JURIDICA)
        {
            return new T_GENM_BANDEJA_DA().prd_sel_per_juri_razon_social(XPERSONA_JURIDICA);
        }

        public List<T_GENM_BANDEJA> prd_select_bandeja_total_pa(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_DA().prd_select_bandeja_total_pa(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Estado_Aeronave, NumPag, CantRegxPag);
        }
        public List<T_GENM_BANDEJA> prd_select_registro_padm(string rdbEnvio, string txtRazonSocial, string objMatricula)
        {
            return new T_GENM_BANDEJA_DA().prd_select_registro_padm(rdbEnvio, txtRazonSocial, objMatricula);
        }
        public BEReporteParqueAereo prd_select_prepara_reporte_pa()
        {
            return new T_GENM_BANDEJA_DA().prd_select_prepara_reporte_pa();
        }
        public StringBuilder rptParqueAereo(string Id_Persona_Juridica)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();

            T_GENM_BANDEJA T_Genm_Bandeja = new T_GENM_BANDEJA_DA().prd_select_reporte_general_ds(Id_Persona_Juridica);

            strTable.Append("<table border='1'  >");

            strTable.Append("<thead>");
            
            foreach (T_GENM_PERSONA_JURIDICA objPersonaJur in T_Genm_Bandeja.T_Genm_Persona_Juridica)
            {
                if(T_Genm_Bandeja.l_T_Genm_Bandeja.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA).Count() > 0)
                {
                    strTableHeader.Append("<tr>");

                    strTableHeader.Append("<th colspan = '7' style='background-color: #A3EEFF;text-align: center;'>");
                    strTableHeader.Append("EMPRESA : " + objPersonaJur.RAZON_SOCIAL);
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th colspan = '2' style='background-color: #A3EEFF;text-align: center;'>");
                    strTableHeader.Append("RUC : " + objPersonaJur.RUC);
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("</tr>");

                    strTableHeader.Append("<tr>");


                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("Matrícula");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("Número Serie");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("Categoría");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("Tipo Aeronave");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("FABRICANTE");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("MODELO");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("Tipo Servicio");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("RAP");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th style='background-color: #A4A4A4;text-align: center;'>");
                    strTableHeader.Append("ESTADO DEL REGISTRO AERONAVE");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("</tr>");

                    foreach (T_GENM_BANDEJA obj in T_Genm_Bandeja.l_T_Genm_Bandeja.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA ))
                    {

                        strTableHeader.Append("<tr>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.MATRICULA);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.NUMERO_SERIE);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.XCATEGORIAAERONAVE);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.DES_TIPO_AERONAVE);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.XFABRICANTE_PA);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.XMODELO_PA);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.DES_TIPO_SERVICIO);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.XDESRAP);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td>");
                        strTableHeader.Append(obj.DES_REGISTRO_AERONAVE);
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");

                    }

                }
            }
            strTable.Append(strTableHeader.ToString());

            strTable.Append("</thead>");

            strTableBody.Append("<tbody>");

            strTableBody.Append("</tbody>");
            

            strTableFoot.Append("</table>");

            strTable.Append(strTableBody.ToString());
            strTable.Append(strTableFoot.ToString());

            return strTable;
        }

        public BEReporteParqueAereo prd_sel_prepara_rpt_pa_admin()
        {
            return new T_GENM_BANDEJA_DA().prd_sel_prepara_rpt_pa_admin();
        }

        public Dictionary<string, object> prd_Changue_estadoPA(string xid_aeronave_pa, string str_matricula, string xid_estado_aeronave, int id_new_estado)
        {
            return new T_GENM_BANDEJA_DA().prd_Changue_estadoPA(xid_aeronave_pa, str_matricula, xid_estado_aeronave, id_new_estado);
        }
        public T_GENM_BANDEJA prd_get_datos_parte_mensual(string str_matricula, string str_serie)
        {
            return new T_GENM_BANDEJA_DA().prd_get_datos_parte_mensual(str_matricula, str_serie);
        }

    }
}

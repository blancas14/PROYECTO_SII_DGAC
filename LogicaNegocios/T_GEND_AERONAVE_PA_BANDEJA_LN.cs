using AccesoDatos;
using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using static Entidades.Charts.BE_BasicLine;

namespace LogicaNegocios
{
    public class T_GEND_AERONAVE_PA_BANDEJA_LN
    {
        public Dictionary<string, object> prd_inserta_bandeja_envio(T_GEND_AERONAVE_PA_BANDEJA o_TGEND_AERONAVEPABANDEJA)
        {
            return new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_inserta_bandeja_envio(o_TGEND_AERONAVEPABANDEJA);
        }
        public Dictionary<string, object> prd_reg_aeronave_cambios_pa(T_GEND_AERONAVE_PA_BANDEJA o_TGEND_AERONAVEPABANDEJA, string XPERSONA_JURIDICA)
        {
            return new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_reg_aeronave_cambios_pa(o_TGEND_AERONAVEPABANDEJA, XPERSONA_JURIDICA);
        }

        public Dictionary<string, object> prd_recepciona_bandeja(T_GEND_AERONAVE_PA_BANDEJA o_TGEND_AERONAVEPABANDEJA)
        {
            return new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_recepciona_bandeja(o_TGEND_AERONAVEPABANDEJA);
        }
        public Dictionary<string, object> prd_inserta_bandeja_devolucion(T_GEND_AERONAVE_PA_BANDEJA o_TGEND_AERONAVEPABANDEJA)
        {
            return new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_inserta_bandeja_devolucion(o_TGEND_AERONAVEPABANDEJA);
        }


        //AERONAVE
        //exporta 1.2
        public StringBuilder rpt_EstadisticodHorasVueloXAeronave(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();

            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_EstadisticoHorasVueloXAeronave(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<style>table {border: 2px solid #000000;}td {border-color: #E6E6E6;}</style>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("CUADRO ESTADISTICO DE PARTE MENSUAL DE AERONAVES <br> HORAS DE VUELO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td style='width:50px;text-align: center; '><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>N° DE MATRICULA</b></td>");
            strTableCabeza.Append("<td style='width:150px;text-align:center; '><b>MARCA Y MODELO DE AERONAVE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ENE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>FEB</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ABR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAY</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUN</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUL</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>AGO</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>SET</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>OCT</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>NOV</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>DIC</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");

            int cont =0;
            int reg_mes;
            int tot_right_hora=0;
            int tot_right_min=0;

            int tot_bottom_hora_1 = 0;
            int tot_bottom_min_1 = 0;

            int tot_bottom_hora_2 = 0;
            int tot_bottom_min_2 = 0;

            int tot_bottom_hora_3 = 0;
            int tot_bottom_min_3 = 0;

            int tot_bottom_hora_4 = 0;
            int tot_bottom_min_4 = 0;

            int tot_bottom_hora_5 = 0;
            int tot_bottom_min_5 = 0;

            int tot_bottom_hora_6 = 0;
            int tot_bottom_min_6 = 0;

            int tot_bottom_hora_7 = 0;
            int tot_bottom_min_7 = 0;

            int tot_bottom_hora_8 = 0;
            int tot_bottom_min_8 = 0;

            int tot_bottom_hora_9 = 0;
            int tot_bottom_min_9 = 0;

            int tot_bottom_hora_10 = 0;
            int tot_bottom_min_10 = 0;

            int tot_bottom_hora_11 = 0;
            int tot_bottom_min_11 = 0;

            int tot_bottom_hora_12 = 0;
            int tot_bottom_min_12 = 0;

            int tot_bottom_hora_G = 0;
            int tot_bottom_min_G = 0;

            string hora;

            foreach (T_GENM_PERSONA_JURIDICA obj_Persona_Juridica in T_Genm_Plan_Vigilancia.l_Genm_Persona_Juridica)
            {
                cont = 1;
                strTableBody.Append("<div align='center'><b>" + obj_Persona_Juridica.RAZON_SOCIAL+ "</b></div>");

                strTableBody.Append("<table style='width:1070px;' style='font-size:11px;'>");
                strTableBody.Append(strTableCabeza.ToString());


                 tot_bottom_hora_1 = 0;
                 tot_bottom_min_1 = 0;

                 tot_bottom_hora_2 = 0;
                 tot_bottom_min_2 = 0;

                 tot_bottom_hora_3 = 0;
                 tot_bottom_min_3 = 0;

                 tot_bottom_hora_4 = 0;
                 tot_bottom_min_4 = 0;

                 tot_bottom_hora_5 = 0;
                 tot_bottom_min_5 = 0;

                 tot_bottom_hora_6 = 0;
                 tot_bottom_min_6 = 0;

                 tot_bottom_hora_7 = 0;
                 tot_bottom_min_7 = 0;

                 tot_bottom_hora_8 = 0;
                 tot_bottom_min_8 = 0;

                 tot_bottom_hora_9 = 0;
                 tot_bottom_min_9 = 0;

                 tot_bottom_hora_10 = 0;
                 tot_bottom_min_10 = 0;

                 tot_bottom_hora_11 = 0;
                 tot_bottom_min_11 = 0;

                 tot_bottom_hora_12 = 0;
                 tot_bottom_min_12 = 0;

                foreach (T_GENM_AERONAVE_PA obj_Matricula_Aeronave in T_Genm_Plan_Vigilancia.l_Genm_Aeronave_Matricula.Where(p=>p.ID_PERSONA_JURIDICA==obj_Persona_Juridica.ID_PERSONA_JURIDICA))
                {

                    tot_right_hora = 0;
                    tot_right_min = 0;

                    strTableBody.Append("<tr>");
                    strTableBody.Append("<td style='text-align: center;'>" + cont.ToString() + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + obj_Matricula_Aeronave.MATRICULA + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + obj_Matricula_Aeronave.XMODELO_PA + "</td>");

                    //mes ENERO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).Count();
                    if(reg_mes==0){
                        strTableBody.Append("<td></td>");

                        tot_bottom_hora_1=tot_bottom_hora_1+reg_mes;
                        tot_bottom_min_1 = tot_bottom_min_1 + reg_mes;

                    }else{
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora+Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min+Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO);

                        tot_bottom_hora_1 = tot_bottom_hora_1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA);
                        tot_bottom_min_1 = tot_bottom_min_1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO);

                    }

                    //mes FEBRERO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).Count();
                    if (reg_mes == 0){
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_2 = tot_bottom_hora_2 + reg_mes;
                        tot_bottom_min_2 = tot_bottom_min_2 + reg_mes;
                    }
                    else{
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO);

                        tot_bottom_hora_2 = tot_bottom_hora_2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA);
                        tot_bottom_min_2 = tot_bottom_min_2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO);
                    }

                    //mes MARZO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_3 = tot_bottom_hora_3 + reg_mes;
                        tot_bottom_min_3 = tot_bottom_min_3 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO);

                        tot_bottom_hora_3 = tot_bottom_hora_3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA);
                        tot_bottom_min_3 = tot_bottom_min_3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO);
                    }

                    //mes ABRIL
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_4 = tot_bottom_hora_4 + reg_mes;
                        tot_bottom_min_4 = tot_bottom_min_4 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO);

                        tot_bottom_hora_4 = tot_bottom_hora_4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA);
                        tot_bottom_min_4 = tot_bottom_min_4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO);

                    }

                    //mes MAYO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_5 = tot_bottom_hora_5 + reg_mes;
                        tot_bottom_min_5 = tot_bottom_min_5 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO);

                        tot_bottom_hora_5 = tot_bottom_hora_5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA);
                        tot_bottom_min_5 = tot_bottom_min_5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO);
                    }

                    //mes JUNIO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_6 = tot_bottom_hora_6 + reg_mes;
                        tot_bottom_min_6 = tot_bottom_min_6 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO);

                        tot_bottom_hora_6 = tot_bottom_hora_6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA);
                        tot_bottom_min_6 = tot_bottom_min_6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO);
                    }

                    //mes JULIO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_7 = tot_bottom_hora_7 + reg_mes;
                        tot_bottom_min_7 = tot_bottom_min_7 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO);

                        tot_bottom_hora_7 = tot_bottom_hora_7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA);
                        tot_bottom_min_7 = tot_bottom_min_7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO);
                    }

                    //mes AGOSTO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_8 = tot_bottom_hora_8 + reg_mes;
                        tot_bottom_min_8 = tot_bottom_min_8 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO);

                        tot_bottom_hora_8 = tot_bottom_hora_8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA);
                        tot_bottom_min_8 = tot_bottom_min_8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO);
                    }

                    //mes SETIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");

                        tot_bottom_hora_9 = tot_bottom_hora_9 + reg_mes;
                        tot_bottom_min_9 = tot_bottom_min_9 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO);

                        tot_bottom_hora_9 = tot_bottom_hora_9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA);
                        tot_bottom_min_9 = tot_bottom_min_9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO);
                    }

                    //mes OCTUBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_10 = tot_bottom_hora_10 + reg_mes;
                        tot_bottom_min_10 = tot_bottom_min_10 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO);

                        tot_bottom_hora_10 = tot_bottom_hora_10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA);
                        tot_bottom_min_10 = tot_bottom_min_10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO);
                    }

                    //mes NOVIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_11 = tot_bottom_hora_11 + reg_mes;
                        tot_bottom_min_11 = tot_bottom_min_11 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO);

                        tot_bottom_hora_11 = tot_bottom_hora_11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA);
                        tot_bottom_min_11 = tot_bottom_min_11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO);
                    }

                    //mes DICIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_12 = tot_bottom_hora_12 + reg_mes;
                        tot_bottom_min_12 = tot_bottom_min_12 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO);

                        tot_bottom_hora_12 = tot_bottom_hora_12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA);
                        tot_bottom_min_12 = tot_bottom_min_12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO);
                    }

                    //CALCULAMOS EL TOTAL

                    tot_right_hora = tot_right_hora + ((int)(tot_right_min / 60));
                    tot_right_min = ((int)(tot_right_min % 60));

                    strTableBody.Append("<td style='text-align: right;'><b>" + tot_right_hora.ToString() + ":" + tot_right_min.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

                    strTableBody.Append("</tr>");

                    cont++;
                }

                tot_bottom_hora_1 = tot_bottom_hora_1 + ((int)(tot_bottom_min_1 / 60));
                tot_bottom_min_1 = ((int)(tot_bottom_min_1 % 60));

                tot_bottom_hora_2 = tot_bottom_hora_2 + ((int)(tot_bottom_min_2 / 60));
                tot_bottom_min_2 = ((int)(tot_bottom_min_2 % 60));

                tot_bottom_hora_3 = tot_bottom_hora_3 + ((int)(tot_bottom_min_3 / 60));
                tot_bottom_min_3 = ((int)(tot_bottom_min_3 % 60));

                tot_bottom_hora_4 = tot_bottom_hora_4 + ((int)(tot_bottom_min_4 / 60));
                tot_bottom_min_4 = ((int)(tot_bottom_min_4 % 60));

                tot_bottom_hora_5 = tot_bottom_hora_5 + ((int)(tot_bottom_min_5 / 60));
                tot_bottom_min_5 = ((int)(tot_bottom_min_5 % 60));

                tot_bottom_hora_6 = tot_bottom_hora_6 + ((int)(tot_bottom_min_6 / 60));
                tot_bottom_min_6 = ((int)(tot_bottom_min_6 % 60));

                tot_bottom_hora_7 = tot_bottom_hora_7 + ((int)(tot_bottom_min_7 / 60));
                tot_bottom_min_7 = ((int)(tot_bottom_min_7 % 60));

                tot_bottom_hora_8 = tot_bottom_hora_8 + ((int)(tot_bottom_min_8 / 60));
                tot_bottom_min_8 = ((int)(tot_bottom_min_8 % 60));

                tot_bottom_hora_9 = tot_bottom_hora_9 + ((int)(tot_bottom_min_9 / 60));
                tot_bottom_min_9 = ((int)(tot_bottom_min_9 % 60));

                tot_bottom_hora_10 = tot_bottom_hora_10 + ((int)(tot_bottom_min_10 / 60));
                tot_bottom_min_10 = ((int)(tot_bottom_min_10 % 60));

                tot_bottom_hora_11 = tot_bottom_hora_11 + ((int)(tot_bottom_min_11 / 60));
                tot_bottom_min_11 = ((int)(tot_bottom_min_11 % 60));

                tot_bottom_hora_12 = tot_bottom_hora_12 + ((int)(tot_bottom_min_12 / 60));
                tot_bottom_min_12 = ((int)(tot_bottom_min_12 % 60));

                tot_bottom_hora_G=tot_bottom_hora_1+tot_bottom_hora_2+tot_bottom_hora_3+tot_bottom_hora_4+tot_bottom_hora_5+tot_bottom_hora_6+tot_bottom_hora_7+tot_bottom_hora_8+tot_bottom_hora_9+tot_bottom_hora_10+tot_bottom_hora_11+tot_bottom_hora_12;
                tot_bottom_min_G=tot_bottom_min_1+tot_bottom_min_2+tot_bottom_min_3+tot_bottom_min_4+tot_bottom_min_5+tot_bottom_min_6+tot_bottom_min_7+tot_bottom_min_8+tot_bottom_min_9+tot_bottom_min_10+tot_bottom_min_11+tot_bottom_min_12;

                tot_bottom_hora_G=tot_bottom_hora_G+((int)(tot_bottom_min_G / 60));
                tot_bottom_min_G=((int)(tot_bottom_min_G % 60));


                strTableBody.Append("<tr>");
                strTableBody.Append("<td colspan='3' style='text-align: center;'><b>TOTAL</b></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_1.ToString() + ":" + tot_bottom_min_1.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_2.ToString() + ":" + tot_bottom_min_2.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_3.ToString() + ":" + tot_bottom_min_3.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_4.ToString() + ":" + tot_bottom_min_4.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_5.ToString() + ":" + tot_bottom_min_5.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_6.ToString() + ":" + tot_bottom_min_6.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_7.ToString() + ":" + tot_bottom_min_7.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_8.ToString() + ":" + tot_bottom_min_8.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_9.ToString() + ":" + tot_bottom_min_9.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_10.ToString() + ":" + tot_bottom_min_10.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_11.ToString() + ":" + tot_bottom_min_11.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_12.ToString() + ":" + tot_bottom_min_12.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_G.ToString() + ":" + tot_bottom_min_G.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("</tr>");

                strTableBody.Append("</table><br><br>");

                strTable.Append(strTableBody.ToString());

                strTableBody.Clear();
            }

            strTable.Append("</div>");

            strTable.Append("</body>");

            strTable.Append("</html>");

            return strTable;

        }
        //1.2
        public StringBuilder rpt_EstadisticodHorasVueloXAeronaveView(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();

            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_EstadisticoHorasVueloXAeronave(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if(DataUtil.NullString(Id_TipoAeronave).Trim()!="0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("",1,999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave+l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION+", ";
                }
                Str_TipoAeronave = "("+Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1)+")";
            }
            


            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("CUADRO ESTADISTICO DE PARTE MENSUAL DE AERONAVES <br> HORAS DE VUELO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td style='width:50px;text-align: center; '><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>N° DE MATRICULA</b></td>");
            strTableCabeza.Append("<td style='width:150px;text-align:center; '><b>MARCA Y MODELO DE AERONAVE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ENE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>FEB</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ABR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAY</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUN</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUL</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>AGO</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>SET</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>OCT</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>NOV</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>DIC</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");

            int cont = 0;
            int reg_mes;
            int tot_right_hora = 0;
            int tot_right_min = 0;

            int tot_bottom_hora_1 = 0;
            int tot_bottom_min_1 = 0;

            int tot_bottom_hora_2 = 0;
            int tot_bottom_min_2 = 0;

            int tot_bottom_hora_3 = 0;
            int tot_bottom_min_3 = 0;

            int tot_bottom_hora_4 = 0;
            int tot_bottom_min_4 = 0;

            int tot_bottom_hora_5 = 0;
            int tot_bottom_min_5 = 0;

            int tot_bottom_hora_6 = 0;
            int tot_bottom_min_6 = 0;

            int tot_bottom_hora_7 = 0;
            int tot_bottom_min_7 = 0;

            int tot_bottom_hora_8 = 0;
            int tot_bottom_min_8 = 0;

            int tot_bottom_hora_9 = 0;
            int tot_bottom_min_9 = 0;

            int tot_bottom_hora_10 = 0;
            int tot_bottom_min_10 = 0;

            int tot_bottom_hora_11 = 0;
            int tot_bottom_min_11 = 0;

            int tot_bottom_hora_12 = 0;
            int tot_bottom_min_12 = 0;

            int tot_bottom_hora_G = 0;
            int tot_bottom_min_G = 0;

            string hora;

            foreach (T_GENM_PERSONA_JURIDICA obj_Persona_Juridica in T_Genm_Plan_Vigilancia.l_Genm_Persona_Juridica)
            {
                cont = 1;
                strTableBody.Append("<div align='center'><b>" + obj_Persona_Juridica.RAZON_SOCIAL + "</b></div>");

                strTableBody.Append("<table border=1 style='width:1070px;' style='font-size:11px;'>");
                strTableBody.Append(strTableCabeza.ToString());


                tot_bottom_hora_1 = 0;
                tot_bottom_min_1 = 0;

                tot_bottom_hora_2 = 0;
                tot_bottom_min_2 = 0;

                tot_bottom_hora_3 = 0;
                tot_bottom_min_3 = 0;

                tot_bottom_hora_4 = 0;
                tot_bottom_min_4 = 0;

                tot_bottom_hora_5 = 0;
                tot_bottom_min_5 = 0;

                tot_bottom_hora_6 = 0;
                tot_bottom_min_6 = 0;

                tot_bottom_hora_7 = 0;
                tot_bottom_min_7 = 0;

                tot_bottom_hora_8 = 0;
                tot_bottom_min_8 = 0;

                tot_bottom_hora_9 = 0;
                tot_bottom_min_9 = 0;

                tot_bottom_hora_10 = 0;
                tot_bottom_min_10 = 0;

                tot_bottom_hora_11 = 0;
                tot_bottom_min_11 = 0;

                tot_bottom_hora_12 = 0;
                tot_bottom_min_12 = 0;

                foreach (T_GENM_AERONAVE_PA obj_Matricula_Aeronave in T_Genm_Plan_Vigilancia.l_Genm_Aeronave_Matricula.Where(p => p.ID_PERSONA_JURIDICA == obj_Persona_Juridica.ID_PERSONA_JURIDICA))
                {

                    tot_right_hora = 0;
                    tot_right_min = 0;

                    strTableBody.Append("<tr>");
                    strTableBody.Append("<td style='text-align: center;'>" + cont.ToString() + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + obj_Matricula_Aeronave.MATRICULA + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + obj_Matricula_Aeronave.XMODELO_PA + "</td>");

                    //mes ENERO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");

                        tot_bottom_hora_1 = tot_bottom_hora_1 + reg_mes;
                        tot_bottom_min_1 = tot_bottom_min_1 + reg_mes;

                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO);

                        tot_bottom_hora_1 = tot_bottom_hora_1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA);
                        tot_bottom_min_1 = tot_bottom_min_1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO);

                    }

                    //mes FEBRERO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_2 = tot_bottom_hora_2 + reg_mes;
                        tot_bottom_min_2 = tot_bottom_min_2 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO);

                        tot_bottom_hora_2 = tot_bottom_hora_2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA);
                        tot_bottom_min_2 = tot_bottom_min_2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO);
                    }

                    //mes MARZO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_3 = tot_bottom_hora_3 + reg_mes;
                        tot_bottom_min_3 = tot_bottom_min_3 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO);

                        tot_bottom_hora_3 = tot_bottom_hora_3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA);
                        tot_bottom_min_3 = tot_bottom_min_3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO);
                    }

                    //mes ABRIL
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_4 = tot_bottom_hora_4 + reg_mes;
                        tot_bottom_min_4 = tot_bottom_min_4 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO);

                        tot_bottom_hora_4 = tot_bottom_hora_4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA);
                        tot_bottom_min_4 = tot_bottom_min_4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO);

                    }

                    //mes MAYO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_5 = tot_bottom_hora_5 + reg_mes;
                        tot_bottom_min_5 = tot_bottom_min_5 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO);

                        tot_bottom_hora_5 = tot_bottom_hora_5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA);
                        tot_bottom_min_5 = tot_bottom_min_5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO);
                    }

                    //mes JUNIO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_6 = tot_bottom_hora_6 + reg_mes;
                        tot_bottom_min_6 = tot_bottom_min_6 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO);

                        tot_bottom_hora_6 = tot_bottom_hora_6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA);
                        tot_bottom_min_6 = tot_bottom_min_6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO);
                    }

                    //mes JULIO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_7 = tot_bottom_hora_7 + reg_mes;
                        tot_bottom_min_7 = tot_bottom_min_7 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO);

                        tot_bottom_hora_7 = tot_bottom_hora_7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA);
                        tot_bottom_min_7 = tot_bottom_min_7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO);
                    }

                    //mes AGOSTO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_8 = tot_bottom_hora_8 + reg_mes;
                        tot_bottom_min_8 = tot_bottom_min_8 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO);

                        tot_bottom_hora_8 = tot_bottom_hora_8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA);
                        tot_bottom_min_8 = tot_bottom_min_8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO);
                    }

                    //mes SETIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");

                        tot_bottom_hora_9 = tot_bottom_hora_9 + reg_mes;
                        tot_bottom_min_9 = tot_bottom_min_9 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO);

                        tot_bottom_hora_9 = tot_bottom_hora_9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA);
                        tot_bottom_min_9 = tot_bottom_min_9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO);
                    }

                    //mes OCTUBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_10 = tot_bottom_hora_10 + reg_mes;
                        tot_bottom_min_10 = tot_bottom_min_10 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO);

                        tot_bottom_hora_10 = tot_bottom_hora_10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA);
                        tot_bottom_min_10 = tot_bottom_min_10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO);
                    }

                    //mes NOVIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_11 = tot_bottom_hora_11 + reg_mes;
                        tot_bottom_min_11 = tot_bottom_min_11 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO);

                        tot_bottom_hora_11 = tot_bottom_hora_11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA);
                        tot_bottom_min_11 = tot_bottom_min_11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO);
                    }

                    //mes DICIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td></td>");
                        tot_bottom_hora_12 = tot_bottom_hora_12 + reg_mes;
                        tot_bottom_min_12 = tot_bottom_min_12 + reg_mes;
                    }
                    else
                    {
                        hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA.ToString() + ":" + T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO.ToString().PadLeft(2, '0');
                        strTableBody.Append("<td style='text-align: right;'>" + hora.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                        tot_right_hora = tot_right_hora + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA);
                        tot_right_min = tot_right_min + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO);

                        tot_bottom_hora_12 = tot_bottom_hora_12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA);
                        tot_bottom_min_12 = tot_bottom_min_12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO);
                    }

                    //CALCULAMOS EL TOTAL

                    tot_right_hora = tot_right_hora + ((int)(tot_right_min / 60));
                    tot_right_min = ((int)(tot_right_min % 60));

                    strTableBody.Append("<td style='text-align: right;'><b>" + tot_right_hora.ToString() + ":" + tot_right_min.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

                    strTableBody.Append("</tr>");

                    cont++;
                }

                tot_bottom_hora_1 = tot_bottom_hora_1 + ((int)(tot_bottom_min_1 / 60));
                tot_bottom_min_1 = ((int)(tot_bottom_min_1 % 60));

                tot_bottom_hora_2 = tot_bottom_hora_2 + ((int)(tot_bottom_min_2 / 60));
                tot_bottom_min_2 = ((int)(tot_bottom_min_2 % 60));

                tot_bottom_hora_3 = tot_bottom_hora_3 + ((int)(tot_bottom_min_3 / 60));
                tot_bottom_min_3 = ((int)(tot_bottom_min_3 % 60));

                tot_bottom_hora_4 = tot_bottom_hora_4 + ((int)(tot_bottom_min_4 / 60));
                tot_bottom_min_4 = ((int)(tot_bottom_min_4 % 60));

                tot_bottom_hora_5 = tot_bottom_hora_5 + ((int)(tot_bottom_min_5 / 60));
                tot_bottom_min_5 = ((int)(tot_bottom_min_5 % 60));

                tot_bottom_hora_6 = tot_bottom_hora_6 + ((int)(tot_bottom_min_6 / 60));
                tot_bottom_min_6 = ((int)(tot_bottom_min_6 % 60));

                tot_bottom_hora_7 = tot_bottom_hora_7 + ((int)(tot_bottom_min_7 / 60));
                tot_bottom_min_7 = ((int)(tot_bottom_min_7 % 60));

                tot_bottom_hora_8 = tot_bottom_hora_8 + ((int)(tot_bottom_min_8 / 60));
                tot_bottom_min_8 = ((int)(tot_bottom_min_8 % 60));

                tot_bottom_hora_9 = tot_bottom_hora_9 + ((int)(tot_bottom_min_9 / 60));
                tot_bottom_min_9 = ((int)(tot_bottom_min_9 % 60));

                tot_bottom_hora_10 = tot_bottom_hora_10 + ((int)(tot_bottom_min_10 / 60));
                tot_bottom_min_10 = ((int)(tot_bottom_min_10 % 60));

                tot_bottom_hora_11 = tot_bottom_hora_11 + ((int)(tot_bottom_min_11 / 60));
                tot_bottom_min_11 = ((int)(tot_bottom_min_11 % 60));

                tot_bottom_hora_12 = tot_bottom_hora_12 + ((int)(tot_bottom_min_12 / 60));
                tot_bottom_min_12 = ((int)(tot_bottom_min_12 % 60));

                tot_bottom_hora_G = tot_bottom_hora_1 + tot_bottom_hora_2 + tot_bottom_hora_3 + tot_bottom_hora_4 + tot_bottom_hora_5 + tot_bottom_hora_6 + tot_bottom_hora_7 + tot_bottom_hora_8 + tot_bottom_hora_9 + tot_bottom_hora_10 + tot_bottom_hora_11 + tot_bottom_hora_12;
                tot_bottom_min_G = tot_bottom_min_1 + tot_bottom_min_2 + tot_bottom_min_3 + tot_bottom_min_4 + tot_bottom_min_5 + tot_bottom_min_6 + tot_bottom_min_7 + tot_bottom_min_8 + tot_bottom_min_9 + tot_bottom_min_10 + tot_bottom_min_11 + tot_bottom_min_12;

                tot_bottom_hora_G = tot_bottom_hora_G + ((int)(tot_bottom_min_G / 60));
                tot_bottom_min_G = ((int)(tot_bottom_min_G % 60));


                strTableBody.Append("<tr>");
                strTableBody.Append("<td colspan='3' style='text-align: center;'><b>TOTAL</b></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_1.ToString() + ":" + tot_bottom_min_1.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_2.ToString() + ":" + tot_bottom_min_2.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_3.ToString() + ":" + tot_bottom_min_3.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_4.ToString() + ":" + tot_bottom_min_4.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_5.ToString() + ":" + tot_bottom_min_5.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_6.ToString() + ":" + tot_bottom_min_6.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_7.ToString() + ":" + tot_bottom_min_7.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_8.ToString() + ":" + tot_bottom_min_8.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_9.ToString() + ":" + tot_bottom_min_9.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_10.ToString() + ":" + tot_bottom_min_10.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_11.ToString() + ":" + tot_bottom_min_11.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_12.ToString() + ":" + tot_bottom_min_12.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_G.ToString() + ":" + tot_bottom_min_G.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("</tr>");

                strTableBody.Append("</table><br><br>");

                strTable.Append(strTableBody.ToString());

                strTableBody.Clear();
            }

            strTable.Append("</div>");

            strTable.Append("</body>");

            strTable.Append("</html>");

            return strTable;

        }
        //exporta 1.1
        public StringBuilder rpt_ParteMensualAeronave(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();


            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().rpt_ParteMensualAeronave(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parte Mensual de Aeronaves</title>");
            strTable.Append("</head>");
            strTable.Append("<style>table {border: 2px solid #000000;}td {border-color: #E6E6E6;}</style>");
            strTable.Append("<body>");

            strTableHeader.Append("<h3 style='font-family: Arial;text-align: center;'>");
            strTableHeader.Append("PARTE MENSUAL DE AERONAVES</h3><h4 style='font-family: Arial; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION + " / MES : " + T_Genm_Plan_Vigilancia.l_TMae_Mes.Where(P => P.ID_MES == Convert.ToInt32(Id_Mes)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td width='300px;' rowspan='2' style='width:300px;text-align: center;'><b>COMPAÑIAS</b></td>");
            strTableCabeza.Append("<td width='70px;' rowspan='2' style='width:70px;text-align: center;'><b>N° MATRICULA</b></td>");
            strTableCabeza.Append("<td width='200px;' rowspan='2'  style='width:200px;text-align: center;'><b>MARCA Y MODELO DE AERONAVE</b></td>");
            strTableCabeza.Append("<td width='150px;' rowspan='2' style='width:150px;text-align: center;'><b>Nro DE SERIE DEL AERONAVE</b></td>");
            strTableCabeza.Append("<td width='120px;' rowspan='2' style='width:120px;text-align: center;'><b>ESTADO AERONAVE</b></td>");
            strTableCabeza.Append("<td width='30px;' rowspan='2' style='width:30px;text-align: center;'><b>H/C</b></td>");
            strTableCabeza.Append("<td width='510px;' colspan='9'style='width:510px;text-align: center;'><b>HORAS (H) / CICLOS (C)</b></td>");
            strTableCabeza.Append("</tr>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");

            strTableCabeza.Append("<td width='60px;' style='width:60px;text-align: center;'><b>FECHA U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GRAL ANTERIOR</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>EN EL MES</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GENERAL</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>LIMITE Overhault</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DESDE EL ULTIMO OVER</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DISPONIBLIDAD OPERAR.</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>OBSERVACIONES</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append("<table width='1450px;' style='font-size:11px;'>");
            strTable.Append(strTableCabeza.ToString());




            int registros;

            string color_empresa = "";

            foreach (T_GENM_AERONAVE_PA obj_tegnm_aeronave_pa in T_Genm_Plan_Vigilancia.l_Genm_Aeronave_Matricula)
            {

                color_empresa = "#FFFFFF";



                List<T_GENM_PARTE_MOTOR_PA> obj_parte_aeronave = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == obj_tegnm_aeronave_pa.ID_PERSONA_JURIDICA
                                                                                                                && p.CONTREGISTRO == obj_tegnm_aeronave_pa.CONTREGISTRO).ToList();
                registros = obj_parte_aeronave.Count();



                strTableBody.Append("<tr style='background-color:" + color_empresa + "'>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.ROWN.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + obj_tegnm_aeronave_pa.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.MATRICULA.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.XMODELO_PA.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.NUMERO_SERIE.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.DESCRIPCION.ToString() + "</td>");
                strTableBody.Append("<td></td>");
                if (registros == 0)
                {
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");

                }
                else
                {
                    strTableBody.Append("<td style='text-align: center;'>" + obj_parte_aeronave.First().XHORA_FECHA_TURM + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HTOTAL_GENERAL_ANT + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HTOTAL_MES + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HTOTAL_ACUMULADO + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HLIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td ></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HULTIMO_LIMITE_OVERHAUL + "</td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HDISP_OPERACION + "</td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HORA_OBSERVACION + "" + obj_parte_aeronave.First().CICLO_OBSERVACION + "</td>");
                }

                strTableBody.Append("</tr>");

            }

            strTable.Append(strTableBody.ToString());



            strTable.Append("</table>");


            return strTable;
        }
        //1.1
        public StringBuilder rpt_ParteMensualAeronaveView(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();


            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().rpt_ParteMensualAeronave(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parte Mensual de Aeronaves</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h3 style='font-family: Arial;text-align: center;'>");
            strTableHeader.Append("PARTE MENSUAL DE AERONAVES</h3><h4 style='font-family: Arial; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION + " / MES : " + T_Genm_Plan_Vigilancia.l_TMae_Mes.Where(P => P.ID_MES == Convert.ToInt32(Id_Mes)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td width='300px;' rowspan='2' style='width:300px;text-align: center;'><b>COMPAÑIAS</b></td>");
            strTableCabeza.Append("<td width='70px;' rowspan='2' style='width:70px;text-align: center;'><b>N° MATRICULA</b></td>");
            strTableCabeza.Append("<td width='200px;' rowspan='2'  style='width:200px;text-align: center;'><b>MARCA Y MODELO DE AERONAVE</b></td>");
            strTableCabeza.Append("<td width='150px;' rowspan='2' style='width:150px;text-align: center;'><b>Nro DE SERIE DEL AERONAVE</b></td>");
            strTableCabeza.Append("<td width='120px;' rowspan='2' style='width:120px;text-align: center;'><b>ESTADO AERONAVE</b></td>");
            strTableCabeza.Append("<td width='30px;' rowspan='2' style='width:30px;text-align: center;'><b>H/C</b></td>");
            strTableCabeza.Append("<td width='510px;' colspan='9'style='width:510px;text-align: center;'><b>HORAS (H) / CICLOS (C)</b></td>");
            strTableCabeza.Append("</tr>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");

            strTableCabeza.Append("<td width='60px;' style='width:60px;text-align: center;'><b>FECHA U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GRAL ANTERIOR</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>EN EL MES</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GENERAL</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>LIMITE Overhault</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DESDE EL ULTIMO OVER</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DISPONIBLIDAD OPERAR.</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>OBSERVACIONES</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append("<table border=1 width='1450px;' style='font-size:11px;'>");
            strTable.Append(strTableCabeza.ToString());




            int registros;

            string color_empresa = "";

            foreach (T_GENM_AERONAVE_PA obj_tegnm_aeronave_pa in T_Genm_Plan_Vigilancia.l_Genm_Aeronave_Matricula)
            {

                color_empresa = "#FFFFFF";



                List<T_GENM_PARTE_MOTOR_PA> obj_parte_aeronave = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == obj_tegnm_aeronave_pa.ID_PERSONA_JURIDICA
                                                                                                                && p.CONTREGISTRO == obj_tegnm_aeronave_pa.CONTREGISTRO).ToList();
                registros = obj_parte_aeronave.Count();



                strTableBody.Append("<tr style='background-color:" + color_empresa + "'>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.ROWN.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + obj_tegnm_aeronave_pa.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.MATRICULA.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.XMODELO_PA.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.NUMERO_SERIE.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_tegnm_aeronave_pa.DESCRIPCION.ToString() + "</td>");
                strTableBody.Append("<td></td>");
                if (registros == 0)
                {
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");

                }
                else
                {
                    strTableBody.Append("<td style='text-align: center;'>" + obj_parte_aeronave.First().XHORA_FECHA_TURM + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HTOTAL_GENERAL_ANT + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HTOTAL_MES + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HTOTAL_ACUMULADO + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HLIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td ></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HULTIMO_LIMITE_OVERHAUL + "</td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HDISP_OPERACION + "</td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_aeronave.First().HORA_OBSERVACION + "" + obj_parte_aeronave.First().CICLO_OBSERVACION + "</td>");
                }

                strTableBody.Append("</tr>");

            }

            strTable.Append(strTableBody.ToString());



            strTable.Append("</table>");


            return strTable;
        }
        //exporta 1.3
        public StringBuilder rpt_EstadisticoResumenHorasVuelo(string Id_Persona_Juridica, string Id_Anio, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();
            string Str_Matricula = "";
            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_EstadisticoHorasVueloXAeronave(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<style>table {border: 2px solid #000000;}td {border-color: #E6E6E6;}</style>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("RESUMEN DEL CUADRO ESTADISTICO DE PARTE MENSUAL DE AERONAVES <br> HORAS DE VUELO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'>");

            strTableCabeza.Append("<tr style='background-color:#F5D0A9' >");
            strTableCabeza.Append("<td style='width:50px;text-align: center;'><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td style='width:270px;text-align: center;'><b>COMPAÑIAS</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>ENE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>FEB</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>MAR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>ABR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>MAY</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>JUN</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>JUL</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>AGO</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>SET</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>OCT</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>NOV</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>DIC</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center;'><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");

            int cont = 1;
            int reg_mes;

            int tot_bottom_hora_1 = 0;
            int tot_bottom_min_1 = 0;

            int tot_bottom_hora_2 = 0;
            int tot_bottom_min_2 = 0;

            int tot_bottom_hora_3 = 0;
            int tot_bottom_min_3 = 0;

            int tot_bottom_hora_4 = 0;
            int tot_bottom_min_4 = 0;

            int tot_bottom_hora_5 = 0;
            int tot_bottom_min_5 = 0;

            int tot_bottom_hora_6 = 0;
            int tot_bottom_min_6 = 0;

            int tot_bottom_hora_7 = 0;
            int tot_bottom_min_7 = 0;

            int tot_bottom_hora_8 = 0;
            int tot_bottom_min_8 = 0;

            int tot_bottom_hora_9 = 0;
            int tot_bottom_min_9 = 0;

            int tot_bottom_hora_10 = 0;
            int tot_bottom_min_10 = 0;

            int tot_bottom_hora_11 = 0;
            int tot_bottom_min_11 = 0;

            int tot_bottom_hora_12 = 0;
            int tot_bottom_min_12 = 0;

            int tot_bottom_hora_G = 0;
            int tot_bottom_min_G = 0;

            //CONTADOR POR PERSONA JURIDICA Y POR MES

            int cont_ene = 0, cont_feb = 0, cont_mar = 0, cont_abr = 0, cont_may = 0, cont_jun = 0, cont_jul = 0, cont_ago = 0, cont_set = 0, cont_oct = 0, cont_nov = 0, cont_dic = 0;

            //TOTAL GENERAL

            int tot_bottom_hora_TG1 = 0;
            int tot_bottom_min_TG1 = 0;

            int tot_bottom_hora_TG2 = 0;
            int tot_bottom_min_TG2 = 0;

            int tot_bottom_hora_TG3 = 0;
            int tot_bottom_min_TG3 = 0;

            int tot_bottom_hora_TG4 = 0;
            int tot_bottom_min_TG4 = 0;

            int tot_bottom_hora_TG5 = 0;
            int tot_bottom_min_TG5 = 0;

            int tot_bottom_hora_TG6 = 0;
            int tot_bottom_min_TG6 = 0;

            int tot_bottom_hora_TG7 = 0;
            int tot_bottom_min_TG7 = 0;

            int tot_bottom_hora_TG8 = 0;
            int tot_bottom_min_TG8 = 0;

            int tot_bottom_hora_TG9 = 0;
            int tot_bottom_min_TG9 = 0;

            int tot_bottom_hora_TG10 = 0;
            int tot_bottom_min_TG10 = 0;

            int tot_bottom_hora_TG11 = 0;
            int tot_bottom_min_TG11 = 0;

            int tot_bottom_hora_TG12 = 0;
            int tot_bottom_min_TG12 = 0;

            int tot_bottom_hora_TG = 0;
            int tot_bottom_min_TG = 0;

            strTable.Append("<table  style='width:1070px;' style='font-size:11px;'>");
            strTable.Append(strTableCabeza.ToString());

            foreach (T_GENM_PERSONA_JURIDICA obj_Persona_Juridica in T_Genm_Plan_Vigilancia.l_Genm_Persona_Juridica.OrderBy(p => p.RAZON_SOCIAL))
            {

                cont_ene = 0; cont_feb = 0; cont_mar = 0; cont_abr = 0; cont_may = 0; cont_jun = 0; cont_jul = 0; cont_ago = 0; cont_set = 0; cont_oct = 0; cont_nov = 0; cont_dic = 0;

                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='text-align: center;'>" + cont.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + obj_Persona_Juridica.RAZON_SOCIAL + "</td>");

                tot_bottom_hora_1 = 0;
                tot_bottom_min_1 = 0;

                tot_bottom_hora_2 = 0;
                tot_bottom_min_2 = 0;

                tot_bottom_hora_3 = 0;
                tot_bottom_min_3 = 0;

                tot_bottom_hora_4 = 0;
                tot_bottom_min_4 = 0;

                tot_bottom_hora_5 = 0;
                tot_bottom_min_5 = 0;

                tot_bottom_hora_6 = 0;
                tot_bottom_min_6 = 0;

                tot_bottom_hora_7 = 0;
                tot_bottom_min_7 = 0;

                tot_bottom_hora_8 = 0;
                tot_bottom_min_8 = 0;

                tot_bottom_hora_9 = 0;
                tot_bottom_min_9 = 0;

                tot_bottom_hora_10 = 0;
                tot_bottom_min_10 = 0;

                tot_bottom_hora_11 = 0;
                tot_bottom_min_11 = 0;

                tot_bottom_hora_12 = 0;
                tot_bottom_min_12 = 0;

                foreach (T_GENM_AERONAVE_PA obj_Matricula_Aeronave in T_Genm_Plan_Vigilancia.l_Genm_Aeronave_Matricula.Where(p => p.ID_PERSONA_JURIDICA == obj_Persona_Juridica.ID_PERSONA_JURIDICA))
                {

                    //mes ENERO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_1 = tot_bottom_hora_1 + reg_mes;
                        tot_bottom_min_1 = tot_bottom_min_1 + reg_mes;

                        tot_bottom_hora_TG1 = tot_bottom_hora_TG1 + reg_mes;
                        tot_bottom_min_TG1 = tot_bottom_min_TG1 + reg_mes;

                    }
                    else
                    {
                        cont_ene++;
                        tot_bottom_hora_1 = tot_bottom_hora_1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA);
                        tot_bottom_min_1 = tot_bottom_min_1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG1 = tot_bottom_hora_TG1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA);
                        tot_bottom_min_TG1 = tot_bottom_min_TG1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO);
                    }

                    //mes FEBRERO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_2 = tot_bottom_hora_2 + reg_mes;
                        tot_bottom_min_2 = tot_bottom_min_2 + reg_mes;

                        tot_bottom_hora_TG2 = tot_bottom_hora_TG2 + reg_mes;
                        tot_bottom_min_TG2 = tot_bottom_min_TG2 + reg_mes;
                    }
                    else
                    {
                        cont_feb++;
                        tot_bottom_hora_2 = tot_bottom_hora_2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA);
                        tot_bottom_min_2 = tot_bottom_min_2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG2 = tot_bottom_hora_TG2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA);
                        tot_bottom_min_TG2 = tot_bottom_min_TG2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO);
                    }

                    //mes MARZO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_3 = tot_bottom_hora_3 + reg_mes;
                        tot_bottom_min_3 = tot_bottom_min_3 + reg_mes;

                        tot_bottom_hora_TG3 = tot_bottom_hora_TG3 + reg_mes;
                        tot_bottom_min_TG3 = tot_bottom_min_TG3 + reg_mes;
                    }
                    else
                    {
                        cont_mar++;
                        tot_bottom_hora_3 = tot_bottom_hora_3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA);
                        tot_bottom_min_3 = tot_bottom_min_3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG3 = tot_bottom_hora_TG3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA);
                        tot_bottom_min_TG3 = tot_bottom_min_TG3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO);
                    }

                    //mes ABRIL
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_4 = tot_bottom_hora_4 + reg_mes;
                        tot_bottom_min_4 = tot_bottom_min_4 + reg_mes;

                        tot_bottom_hora_TG4 = tot_bottom_hora_TG4 + reg_mes;
                        tot_bottom_min_TG4 = tot_bottom_min_TG4 + reg_mes;
                    }
                    else
                    {
                        cont_abr++;
                        tot_bottom_hora_4 = tot_bottom_hora_4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA);
                        tot_bottom_min_4 = tot_bottom_min_4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG4 = tot_bottom_hora_TG4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA);
                        tot_bottom_min_TG4 = tot_bottom_min_TG4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO);
                    }

                    //mes MAYO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_5 = tot_bottom_hora_5 + reg_mes;
                        tot_bottom_min_5 = tot_bottom_min_5 + reg_mes;

                        tot_bottom_hora_TG5 = tot_bottom_hora_TG5 + reg_mes;
                        tot_bottom_min_TG5 = tot_bottom_min_TG5 + reg_mes;
                    }
                    else
                    {
                        cont_may++;
                        tot_bottom_hora_5 = tot_bottom_hora_5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA);
                        tot_bottom_min_5 = tot_bottom_min_5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG5 = tot_bottom_hora_TG5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA);
                        tot_bottom_min_TG5 = tot_bottom_min_TG5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO);
                    }

                    //mes JUNIO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_6 = tot_bottom_hora_6 + reg_mes;
                        tot_bottom_min_6 = tot_bottom_min_6 + reg_mes;

                        tot_bottom_hora_TG6 = tot_bottom_hora_TG6 + reg_mes;
                        tot_bottom_min_TG6 = tot_bottom_min_TG6 + reg_mes;
                    }
                    else
                    {
                        cont_jun++;
                        tot_bottom_hora_6 = tot_bottom_hora_6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA);
                        tot_bottom_min_6 = tot_bottom_min_6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG6 = tot_bottom_hora_TG6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA);
                        tot_bottom_min_TG6 = tot_bottom_min_TG6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO);
                    }

                    //mes JULIO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_7 = tot_bottom_hora_7 + reg_mes;
                        tot_bottom_min_7 = tot_bottom_min_7 + reg_mes;

                        tot_bottom_hora_TG7 = tot_bottom_hora_TG7 + reg_mes;
                        tot_bottom_min_TG7 = tot_bottom_min_TG7 + reg_mes;
                    }
                    else
                    {
                        cont_jul++;
                        tot_bottom_hora_7 = tot_bottom_hora_7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA);
                        tot_bottom_min_7 = tot_bottom_min_7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG7 = tot_bottom_hora_TG7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA);
                        tot_bottom_min_TG7 = tot_bottom_min_TG7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO);
                    }

                    //mes AGOSTO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_8 = tot_bottom_hora_8 + reg_mes;
                        tot_bottom_min_8 = tot_bottom_min_8 + reg_mes;

                        tot_bottom_hora_TG8 = tot_bottom_hora_TG8 + reg_mes;
                        tot_bottom_min_TG8 = tot_bottom_min_TG8 + reg_mes;
                    }
                    else
                    {
                        cont_ago++;
                        tot_bottom_hora_8 = tot_bottom_hora_8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA);
                        tot_bottom_min_8 = tot_bottom_min_8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG8 = tot_bottom_hora_TG8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA);
                        tot_bottom_min_TG8 = tot_bottom_min_TG8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO);
                    }

                    //mes SETIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_9 = tot_bottom_hora_9 + reg_mes;
                        tot_bottom_min_9 = tot_bottom_min_9 + reg_mes;

                        tot_bottom_hora_TG9 = tot_bottom_hora_TG9 + reg_mes;
                        tot_bottom_min_TG9 = tot_bottom_min_TG9 + reg_mes;
                    }
                    else
                    {
                        cont_set++;
                        tot_bottom_hora_9 = tot_bottom_hora_9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA);
                        tot_bottom_min_9 = tot_bottom_min_9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG9 = tot_bottom_hora_TG9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA);
                        tot_bottom_min_TG9 = tot_bottom_min_TG9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO);
                    }

                    //mes OCTUBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_10 = tot_bottom_hora_10 + reg_mes;
                        tot_bottom_min_10 = tot_bottom_min_10 + reg_mes;

                        tot_bottom_hora_TG10 = tot_bottom_hora_TG10 + reg_mes;
                        tot_bottom_min_TG10 = tot_bottom_min_TG10 + reg_mes;
                    }
                    else
                    {
                        cont_oct++;
                        tot_bottom_hora_10 = tot_bottom_hora_10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA);
                        tot_bottom_min_10 = tot_bottom_min_10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG10 = tot_bottom_hora_TG10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA);
                        tot_bottom_min_TG10 = tot_bottom_min_TG10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO);
                    }

                    //mes NOVIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_11 = tot_bottom_hora_11 + reg_mes;
                        tot_bottom_min_11 = tot_bottom_min_11 + reg_mes;

                        tot_bottom_hora_TG11 = tot_bottom_hora_TG11 + reg_mes;
                        tot_bottom_min_TG11 = tot_bottom_min_TG11 + reg_mes;
                    }
                    else
                    {
                        cont_nov++;
                        tot_bottom_hora_11 = tot_bottom_hora_11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA);
                        tot_bottom_min_11 = tot_bottom_min_11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG11 = tot_bottom_hora_TG11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA);
                        tot_bottom_min_TG11 = tot_bottom_min_TG11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO);
                    }

                    //mes DICIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_12 = tot_bottom_hora_12 + reg_mes;
                        tot_bottom_min_12 = tot_bottom_min_12 + reg_mes;

                        tot_bottom_hora_TG12 = tot_bottom_hora_TG12 + reg_mes;
                        tot_bottom_min_TG12 = tot_bottom_min_TG12 + reg_mes;
                    }
                    else
                    {
                        cont_dic++;
                        tot_bottom_hora_12 = tot_bottom_hora_12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA);
                        tot_bottom_min_12 = tot_bottom_min_12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG12 = tot_bottom_hora_TG12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA);
                        tot_bottom_min_TG12 = tot_bottom_min_TG12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO);
                    }


                }

                //POR EMPRESA
                tot_bottom_hora_1 = tot_bottom_hora_1 + ((int)(tot_bottom_min_1 / 60));
                tot_bottom_min_1 = ((int)(tot_bottom_min_1 % 60));

                tot_bottom_hora_2 = tot_bottom_hora_2 + ((int)(tot_bottom_min_2 / 60));
                tot_bottom_min_2 = ((int)(tot_bottom_min_2 % 60));

                tot_bottom_hora_3 = tot_bottom_hora_3 + ((int)(tot_bottom_min_3 / 60));
                tot_bottom_min_3 = ((int)(tot_bottom_min_3 % 60));

                tot_bottom_hora_4 = tot_bottom_hora_4 + ((int)(tot_bottom_min_4 / 60));
                tot_bottom_min_4 = ((int)(tot_bottom_min_4 % 60));

                tot_bottom_hora_5 = tot_bottom_hora_5 + ((int)(tot_bottom_min_5 / 60));
                tot_bottom_min_5 = ((int)(tot_bottom_min_5 % 60));

                tot_bottom_hora_6 = tot_bottom_hora_6 + ((int)(tot_bottom_min_6 / 60));
                tot_bottom_min_6 = ((int)(tot_bottom_min_6 % 60));

                tot_bottom_hora_7 = tot_bottom_hora_7 + ((int)(tot_bottom_min_7 / 60));
                tot_bottom_min_7 = ((int)(tot_bottom_min_7 % 60));

                tot_bottom_hora_8 = tot_bottom_hora_8 + ((int)(tot_bottom_min_8 / 60));
                tot_bottom_min_8 = ((int)(tot_bottom_min_8 % 60));

                tot_bottom_hora_9 = tot_bottom_hora_9 + ((int)(tot_bottom_min_9 / 60));
                tot_bottom_min_9 = ((int)(tot_bottom_min_9 % 60));

                tot_bottom_hora_10 = tot_bottom_hora_10 + ((int)(tot_bottom_min_10 / 60));
                tot_bottom_min_10 = ((int)(tot_bottom_min_10 % 60));

                tot_bottom_hora_11 = tot_bottom_hora_11 + ((int)(tot_bottom_min_11 / 60));
                tot_bottom_min_11 = ((int)(tot_bottom_min_11 % 60));

                tot_bottom_hora_12 = tot_bottom_hora_12 + ((int)(tot_bottom_min_12 / 60));
                tot_bottom_min_12 = ((int)(tot_bottom_min_12 % 60));

                tot_bottom_hora_G = tot_bottom_hora_1 + tot_bottom_hora_2 + tot_bottom_hora_3 + tot_bottom_hora_4 + tot_bottom_hora_5 + tot_bottom_hora_6 + tot_bottom_hora_7 + tot_bottom_hora_8 + tot_bottom_hora_9 + tot_bottom_hora_10 + tot_bottom_hora_11 + tot_bottom_hora_12;
                tot_bottom_min_G = tot_bottom_min_1 + tot_bottom_min_2 + tot_bottom_min_3 + tot_bottom_min_4 + tot_bottom_min_5 + tot_bottom_min_6 + tot_bottom_min_7 + tot_bottom_min_8 + tot_bottom_min_9 + tot_bottom_min_10 + tot_bottom_min_11 + tot_bottom_min_12;

                tot_bottom_hora_G = tot_bottom_hora_G + ((int)(tot_bottom_min_G / 60));
                tot_bottom_min_G = ((int)(tot_bottom_min_G % 60));


                if (cont_ene == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_1.ToString() + ":" + tot_bottom_min_1.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_feb == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_2.ToString() + ":" + tot_bottom_min_2.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_mar == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_3.ToString() + ":" + tot_bottom_min_3.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_abr == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_4.ToString() + ":" + tot_bottom_min_4.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_may == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_5.ToString() + ":" + tot_bottom_min_5.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_jun == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_6.ToString() + ":" + tot_bottom_min_6.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_jul == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_7.ToString() + ":" + tot_bottom_min_7.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_ago == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_8.ToString() + ":" + tot_bottom_min_8.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_set == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_9.ToString() + ":" + tot_bottom_min_9.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_oct == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_10.ToString() + ":" + tot_bottom_min_10.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_nov == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_11.ToString() + ":" + tot_bottom_min_11.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_dic == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_12.ToString() + ":" + tot_bottom_min_12.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }

                strTableBody.Append("<td style='text-align: right;'><b> " + tot_bottom_hora_G.ToString() + ":" + tot_bottom_min_G.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("</tr>");



                strTable.Append(strTableBody.ToString());

                strTableBody.Clear();

                cont++;
            }

            //MANEJAR EL RESUMEN DEL REPORTE

            tot_bottom_hora_TG1 = tot_bottom_hora_TG1 + ((int)(tot_bottom_min_TG1 / 60));
            tot_bottom_min_TG1 = ((int)(tot_bottom_min_TG1 % 60));

            tot_bottom_hora_TG2 = tot_bottom_hora_TG2 + ((int)(tot_bottom_min_TG2 / 60));
            tot_bottom_min_TG2 = ((int)(tot_bottom_min_TG2 % 60));

            tot_bottom_hora_TG3 = tot_bottom_hora_TG3 + ((int)(tot_bottom_min_TG3 / 60));
            tot_bottom_min_TG3 = ((int)(tot_bottom_min_TG3 % 60));

            tot_bottom_hora_TG4 = tot_bottom_hora_TG4 + ((int)(tot_bottom_min_TG4 / 60));
            tot_bottom_min_TG4 = ((int)(tot_bottom_min_TG4 % 60));

            tot_bottom_hora_TG5 = tot_bottom_hora_TG5 + ((int)(tot_bottom_min_TG5 / 60));
            tot_bottom_min_TG5 = ((int)(tot_bottom_min_TG5 % 60));

            tot_bottom_hora_TG6 = tot_bottom_hora_TG6 + ((int)(tot_bottom_min_TG6 / 60));
            tot_bottom_min_TG6 = ((int)(tot_bottom_min_TG6 % 60));

            tot_bottom_hora_TG7 = tot_bottom_hora_TG7 + ((int)(tot_bottom_min_TG7 / 60));
            tot_bottom_min_TG7 = ((int)(tot_bottom_min_TG7 % 60));

            tot_bottom_hora_TG8 = tot_bottom_hora_TG8 + ((int)(tot_bottom_min_TG8 / 60));
            tot_bottom_min_TG8 = ((int)(tot_bottom_min_TG8 % 60));

            tot_bottom_hora_TG9 = tot_bottom_hora_TG9 + ((int)(tot_bottom_min_TG9 / 60));
            tot_bottom_min_TG9 = ((int)(tot_bottom_min_TG9 % 60));

            tot_bottom_hora_TG10 = tot_bottom_hora_TG10 + ((int)(tot_bottom_min_TG10 / 60));
            tot_bottom_min_TG10 = ((int)(tot_bottom_min_TG10 % 60));

            tot_bottom_hora_TG11 = tot_bottom_hora_TG11 + ((int)(tot_bottom_min_TG11 / 60));
            tot_bottom_min_TG11 = ((int)(tot_bottom_min_TG11 % 60));

            tot_bottom_hora_TG12 = tot_bottom_hora_TG12 + ((int)(tot_bottom_min_TG12 / 60));
            tot_bottom_min_TG12 = ((int)(tot_bottom_min_TG12 % 60));

            tot_bottom_hora_TG = tot_bottom_hora_TG1 + tot_bottom_hora_TG2 + tot_bottom_hora_TG3 + tot_bottom_hora_TG4 + tot_bottom_hora_TG5 + tot_bottom_hora_TG6 + tot_bottom_hora_TG7 + tot_bottom_hora_TG8 + tot_bottom_hora_TG9 + tot_bottom_hora_TG10 + tot_bottom_hora_TG11 + tot_bottom_hora_TG12;
            tot_bottom_min_TG = tot_bottom_min_TG1 + tot_bottom_min_TG2 + tot_bottom_min_TG3 + tot_bottom_min_TG4 + tot_bottom_min_TG5 + tot_bottom_min_TG6 + tot_bottom_min_TG7 + tot_bottom_min_TG8 + tot_bottom_min_TG9 + tot_bottom_min_TG10 + tot_bottom_min_TG11 + tot_bottom_min_TG12;

            tot_bottom_hora_TG = tot_bottom_hora_TG + ((int)(tot_bottom_min_TG / 60));
            tot_bottom_min_TG = ((int)(tot_bottom_min_TG % 60));

            strTableBody.Append("<tr>");
            strTableBody.Append("<td colspan='2' style='text-align: right;'><b>TOTAL</b></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG1.ToString() + ":" + tot_bottom_min_TG1.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG2.ToString() + ":" + tot_bottom_min_TG2.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG3.ToString() + ":" + tot_bottom_min_TG3.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG4.ToString() + ":" + tot_bottom_min_TG4.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG5.ToString() + ":" + tot_bottom_min_TG5.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG6.ToString() + ":" + tot_bottom_min_TG6.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG7.ToString() + ":" + tot_bottom_min_TG7.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG8.ToString() + ":" + tot_bottom_min_TG8.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG9.ToString() + ":" + tot_bottom_min_TG9.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG10.ToString() + ":" + tot_bottom_min_TG10.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG11.ToString() + ":" + tot_bottom_min_TG11.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG12.ToString() + ":" + tot_bottom_min_TG12.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG.ToString() + ":" + tot_bottom_min_TG.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("</tr>");

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");

            strTable.Append("</div>");

            strTable.Append("</body>");

            strTable.Append("</html>");

            return strTable;
        }
        //1.3
        public StringBuilder rpt_EstadisticoResumenHorasVueloView(string Id_Persona_Juridica, string Id_Anio, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();
            string Str_Matricula = "";
            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_EstadisticoHorasVueloXAeronave(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("RESUMEN DEL CUADRO ESTADISTICO DE PARTE MENSUAL DE AERONAVES <br> HORAS DE VUELO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'>");

            strTableCabeza.Append("<tr style='background-color:#F5D0A9' >");
            strTableCabeza.Append("<td style='width:50px;text-align: center;'><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td style='width:270px;text-align: center;'><b>COMPAÑIAS</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>ENE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>FEB</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>MAR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>ABR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>MAY</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>JUN</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>JUL</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>AGO</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>SET</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>OCT</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>NOV</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center;'><b>DIC</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center;'><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");

            int cont = 1;
            int reg_mes;

            int tot_bottom_hora_1 = 0;
            int tot_bottom_min_1 = 0;

            int tot_bottom_hora_2 = 0;
            int tot_bottom_min_2 = 0;

            int tot_bottom_hora_3 = 0;
            int tot_bottom_min_3 = 0;

            int tot_bottom_hora_4 = 0;
            int tot_bottom_min_4 = 0;

            int tot_bottom_hora_5 = 0;
            int tot_bottom_min_5 = 0;

            int tot_bottom_hora_6 = 0;
            int tot_bottom_min_6 = 0;

            int tot_bottom_hora_7 = 0;
            int tot_bottom_min_7 = 0;

            int tot_bottom_hora_8 = 0;
            int tot_bottom_min_8 = 0;

            int tot_bottom_hora_9 = 0;
            int tot_bottom_min_9 = 0;

            int tot_bottom_hora_10 = 0;
            int tot_bottom_min_10 = 0;

            int tot_bottom_hora_11 = 0;
            int tot_bottom_min_11 = 0;

            int tot_bottom_hora_12 = 0;
            int tot_bottom_min_12 = 0;

            int tot_bottom_hora_G = 0;
            int tot_bottom_min_G = 0;

            //CONTADOR POR PERSONA JURIDICA Y POR MES

            int cont_ene = 0, cont_feb = 0, cont_mar = 0, cont_abr = 0, cont_may = 0, cont_jun = 0, cont_jul = 0, cont_ago = 0, cont_set = 0, cont_oct = 0, cont_nov = 0, cont_dic = 0;

            //TOTAL GENERAL

            int tot_bottom_hora_TG1 = 0;
            int tot_bottom_min_TG1 = 0;

            int tot_bottom_hora_TG2 = 0;
            int tot_bottom_min_TG2 = 0;

            int tot_bottom_hora_TG3 = 0;
            int tot_bottom_min_TG3 = 0;

            int tot_bottom_hora_TG4 = 0;
            int tot_bottom_min_TG4 = 0;

            int tot_bottom_hora_TG5 = 0;
            int tot_bottom_min_TG5 = 0;

            int tot_bottom_hora_TG6 = 0;
            int tot_bottom_min_TG6 = 0;

            int tot_bottom_hora_TG7 = 0;
            int tot_bottom_min_TG7 = 0;

            int tot_bottom_hora_TG8 = 0;
            int tot_bottom_min_TG8 = 0;

            int tot_bottom_hora_TG9 = 0;
            int tot_bottom_min_TG9 = 0;

            int tot_bottom_hora_TG10 = 0;
            int tot_bottom_min_TG10 = 0;

            int tot_bottom_hora_TG11 = 0;
            int tot_bottom_min_TG11 = 0;

            int tot_bottom_hora_TG12 = 0;
            int tot_bottom_min_TG12 = 0;

            int tot_bottom_hora_TG = 0;
            int tot_bottom_min_TG = 0;

            strTable.Append("<table border=1  style='width:1070px;' style='font-size:11px;'>");
            strTable.Append(strTableCabeza.ToString());

            foreach (T_GENM_PERSONA_JURIDICA obj_Persona_Juridica in T_Genm_Plan_Vigilancia.l_Genm_Persona_Juridica.OrderBy(p => p.RAZON_SOCIAL))
            {

                cont_ene = 0; cont_feb = 0; cont_mar = 0; cont_abr = 0; cont_may = 0; cont_jun = 0; cont_jul = 0; cont_ago = 0; cont_set = 0; cont_oct = 0; cont_nov = 0; cont_dic = 0;

                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='text-align: center;'>" + cont.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + obj_Persona_Juridica.RAZON_SOCIAL + "</td>");

                tot_bottom_hora_1 = 0;
                tot_bottom_min_1 = 0;

                tot_bottom_hora_2 = 0;
                tot_bottom_min_2 = 0;

                tot_bottom_hora_3 = 0;
                tot_bottom_min_3 = 0;

                tot_bottom_hora_4 = 0;
                tot_bottom_min_4 = 0;

                tot_bottom_hora_5 = 0;
                tot_bottom_min_5 = 0;

                tot_bottom_hora_6 = 0;
                tot_bottom_min_6 = 0;

                tot_bottom_hora_7 = 0;
                tot_bottom_min_7 = 0;

                tot_bottom_hora_8 = 0;
                tot_bottom_min_8 = 0;

                tot_bottom_hora_9 = 0;
                tot_bottom_min_9 = 0;

                tot_bottom_hora_10 = 0;
                tot_bottom_min_10 = 0;

                tot_bottom_hora_11 = 0;
                tot_bottom_min_11 = 0;

                tot_bottom_hora_12 = 0;
                tot_bottom_min_12 = 0;

                foreach (T_GENM_AERONAVE_PA obj_Matricula_Aeronave in T_Genm_Plan_Vigilancia.l_Genm_Aeronave_Matricula.Where(p => p.ID_PERSONA_JURIDICA == obj_Persona_Juridica.ID_PERSONA_JURIDICA))
                {

                    //mes ENERO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_1 = tot_bottom_hora_1 + reg_mes;
                        tot_bottom_min_1 = tot_bottom_min_1 + reg_mes;

                        tot_bottom_hora_TG1 = tot_bottom_hora_TG1 + reg_mes;
                        tot_bottom_min_TG1 = tot_bottom_min_TG1 + reg_mes;

                    }
                    else
                    {
                        cont_ene++;
                        tot_bottom_hora_1 = tot_bottom_hora_1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA);
                        tot_bottom_min_1 = tot_bottom_min_1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG1 = tot_bottom_hora_TG1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_HORA);
                        tot_bottom_min_TG1 = tot_bottom_min_TG1 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 1).First().HORA_MES_MINUTO);
                    }

                    //mes FEBRERO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_2 = tot_bottom_hora_2 + reg_mes;
                        tot_bottom_min_2 = tot_bottom_min_2 + reg_mes;

                        tot_bottom_hora_TG2 = tot_bottom_hora_TG2 + reg_mes;
                        tot_bottom_min_TG2 = tot_bottom_min_TG2 + reg_mes;
                    }
                    else
                    {
                        cont_feb++;
                        tot_bottom_hora_2 = tot_bottom_hora_2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA);
                        tot_bottom_min_2 = tot_bottom_min_2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG2 = tot_bottom_hora_TG2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_HORA);
                        tot_bottom_min_TG2 = tot_bottom_min_TG2 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 2).First().HORA_MES_MINUTO);
                    }

                    //mes MARZO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_3 = tot_bottom_hora_3 + reg_mes;
                        tot_bottom_min_3 = tot_bottom_min_3 + reg_mes;

                        tot_bottom_hora_TG3 = tot_bottom_hora_TG3 + reg_mes;
                        tot_bottom_min_TG3 = tot_bottom_min_TG3 + reg_mes;
                    }
                    else
                    {
                        cont_mar++;
                        tot_bottom_hora_3 = tot_bottom_hora_3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA);
                        tot_bottom_min_3 = tot_bottom_min_3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG3 = tot_bottom_hora_TG3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_HORA);
                        tot_bottom_min_TG3 = tot_bottom_min_TG3 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 3).First().HORA_MES_MINUTO);
                    }

                    //mes ABRIL
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_4 = tot_bottom_hora_4 + reg_mes;
                        tot_bottom_min_4 = tot_bottom_min_4 + reg_mes;

                        tot_bottom_hora_TG4 = tot_bottom_hora_TG4 + reg_mes;
                        tot_bottom_min_TG4 = tot_bottom_min_TG4 + reg_mes;
                    }
                    else
                    {
                        cont_abr++;
                        tot_bottom_hora_4 = tot_bottom_hora_4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA);
                        tot_bottom_min_4 = tot_bottom_min_4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG4 = tot_bottom_hora_TG4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_HORA);
                        tot_bottom_min_TG4 = tot_bottom_min_TG4 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 4).First().HORA_MES_MINUTO);
                    }

                    //mes MAYO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_5 = tot_bottom_hora_5 + reg_mes;
                        tot_bottom_min_5 = tot_bottom_min_5 + reg_mes;

                        tot_bottom_hora_TG5 = tot_bottom_hora_TG5 + reg_mes;
                        tot_bottom_min_TG5 = tot_bottom_min_TG5 + reg_mes;
                    }
                    else
                    {
                        cont_may++;
                        tot_bottom_hora_5 = tot_bottom_hora_5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA);
                        tot_bottom_min_5 = tot_bottom_min_5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG5 = tot_bottom_hora_TG5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_HORA);
                        tot_bottom_min_TG5 = tot_bottom_min_TG5 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 5).First().HORA_MES_MINUTO);
                    }

                    //mes JUNIO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_6 = tot_bottom_hora_6 + reg_mes;
                        tot_bottom_min_6 = tot_bottom_min_6 + reg_mes;

                        tot_bottom_hora_TG6 = tot_bottom_hora_TG6 + reg_mes;
                        tot_bottom_min_TG6 = tot_bottom_min_TG6 + reg_mes;
                    }
                    else
                    {
                        cont_jun++;
                        tot_bottom_hora_6 = tot_bottom_hora_6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA);
                        tot_bottom_min_6 = tot_bottom_min_6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG6 = tot_bottom_hora_TG6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_HORA);
                        tot_bottom_min_TG6 = tot_bottom_min_TG6 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 6).First().HORA_MES_MINUTO);
                    }

                    //mes JULIO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_7 = tot_bottom_hora_7 + reg_mes;
                        tot_bottom_min_7 = tot_bottom_min_7 + reg_mes;

                        tot_bottom_hora_TG7 = tot_bottom_hora_TG7 + reg_mes;
                        tot_bottom_min_TG7 = tot_bottom_min_TG7 + reg_mes;
                    }
                    else
                    {
                        cont_jul++;
                        tot_bottom_hora_7 = tot_bottom_hora_7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA);
                        tot_bottom_min_7 = tot_bottom_min_7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG7 = tot_bottom_hora_TG7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_HORA);
                        tot_bottom_min_TG7 = tot_bottom_min_TG7 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 7).First().HORA_MES_MINUTO);
                    }

                    //mes AGOSTO
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_8 = tot_bottom_hora_8 + reg_mes;
                        tot_bottom_min_8 = tot_bottom_min_8 + reg_mes;

                        tot_bottom_hora_TG8 = tot_bottom_hora_TG8 + reg_mes;
                        tot_bottom_min_TG8 = tot_bottom_min_TG8 + reg_mes;
                    }
                    else
                    {
                        cont_ago++;
                        tot_bottom_hora_8 = tot_bottom_hora_8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA);
                        tot_bottom_min_8 = tot_bottom_min_8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG8 = tot_bottom_hora_TG8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_HORA);
                        tot_bottom_min_TG8 = tot_bottom_min_TG8 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 8).First().HORA_MES_MINUTO);
                    }

                    //mes SETIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_9 = tot_bottom_hora_9 + reg_mes;
                        tot_bottom_min_9 = tot_bottom_min_9 + reg_mes;

                        tot_bottom_hora_TG9 = tot_bottom_hora_TG9 + reg_mes;
                        tot_bottom_min_TG9 = tot_bottom_min_TG9 + reg_mes;
                    }
                    else
                    {
                        cont_set++;
                        tot_bottom_hora_9 = tot_bottom_hora_9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA);
                        tot_bottom_min_9 = tot_bottom_min_9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG9 = tot_bottom_hora_TG9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_HORA);
                        tot_bottom_min_TG9 = tot_bottom_min_TG9 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 9).First().HORA_MES_MINUTO);
                    }

                    //mes OCTUBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_10 = tot_bottom_hora_10 + reg_mes;
                        tot_bottom_min_10 = tot_bottom_min_10 + reg_mes;

                        tot_bottom_hora_TG10 = tot_bottom_hora_TG10 + reg_mes;
                        tot_bottom_min_TG10 = tot_bottom_min_TG10 + reg_mes;
                    }
                    else
                    {
                        cont_oct++;
                        tot_bottom_hora_10 = tot_bottom_hora_10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA);
                        tot_bottom_min_10 = tot_bottom_min_10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG10 = tot_bottom_hora_TG10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_HORA);
                        tot_bottom_min_TG10 = tot_bottom_min_TG10 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 10).First().HORA_MES_MINUTO);
                    }

                    //mes NOVIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_11 = tot_bottom_hora_11 + reg_mes;
                        tot_bottom_min_11 = tot_bottom_min_11 + reg_mes;

                        tot_bottom_hora_TG11 = tot_bottom_hora_TG11 + reg_mes;
                        tot_bottom_min_TG11 = tot_bottom_min_TG11 + reg_mes;
                    }
                    else
                    {
                        cont_nov++;
                        tot_bottom_hora_11 = tot_bottom_hora_11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA);
                        tot_bottom_min_11 = tot_bottom_min_11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG11 = tot_bottom_hora_TG11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_HORA);
                        tot_bottom_min_TG11 = tot_bottom_min_TG11 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 11).First().HORA_MES_MINUTO);
                    }

                    //mes DICIEMBRE
                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).Count();
                    if (reg_mes == 0)
                    {
                        tot_bottom_hora_12 = tot_bottom_hora_12 + reg_mes;
                        tot_bottom_min_12 = tot_bottom_min_12 + reg_mes;

                        tot_bottom_hora_TG12 = tot_bottom_hora_TG12 + reg_mes;
                        tot_bottom_min_TG12 = tot_bottom_min_TG12 + reg_mes;
                    }
                    else
                    {
                        cont_dic++;
                        tot_bottom_hora_12 = tot_bottom_hora_12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA);
                        tot_bottom_min_12 = tot_bottom_min_12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO);

                        tot_bottom_hora_TG12 = tot_bottom_hora_TG12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_HORA);
                        tot_bottom_min_TG12 = tot_bottom_min_TG12 + Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Aeronave_PA.Where(p => p.CONTREGISTRO == obj_Matricula_Aeronave.CONTREGISTRO && p.XMES == 12).First().HORA_MES_MINUTO);
                    }


                }

                //POR EMPRESA
                tot_bottom_hora_1 = tot_bottom_hora_1 + ((int)(tot_bottom_min_1 / 60));
                tot_bottom_min_1 = ((int)(tot_bottom_min_1 % 60));

                tot_bottom_hora_2 = tot_bottom_hora_2 + ((int)(tot_bottom_min_2 / 60));
                tot_bottom_min_2 = ((int)(tot_bottom_min_2 % 60));

                tot_bottom_hora_3 = tot_bottom_hora_3 + ((int)(tot_bottom_min_3 / 60));
                tot_bottom_min_3 = ((int)(tot_bottom_min_3 % 60));

                tot_bottom_hora_4 = tot_bottom_hora_4 + ((int)(tot_bottom_min_4 / 60));
                tot_bottom_min_4 = ((int)(tot_bottom_min_4 % 60));

                tot_bottom_hora_5 = tot_bottom_hora_5 + ((int)(tot_bottom_min_5 / 60));
                tot_bottom_min_5 = ((int)(tot_bottom_min_5 % 60));

                tot_bottom_hora_6 = tot_bottom_hora_6 + ((int)(tot_bottom_min_6 / 60));
                tot_bottom_min_6 = ((int)(tot_bottom_min_6 % 60));

                tot_bottom_hora_7 = tot_bottom_hora_7 + ((int)(tot_bottom_min_7 / 60));
                tot_bottom_min_7 = ((int)(tot_bottom_min_7 % 60));

                tot_bottom_hora_8 = tot_bottom_hora_8 + ((int)(tot_bottom_min_8 / 60));
                tot_bottom_min_8 = ((int)(tot_bottom_min_8 % 60));

                tot_bottom_hora_9 = tot_bottom_hora_9 + ((int)(tot_bottom_min_9 / 60));
                tot_bottom_min_9 = ((int)(tot_bottom_min_9 % 60));

                tot_bottom_hora_10 = tot_bottom_hora_10 + ((int)(tot_bottom_min_10 / 60));
                tot_bottom_min_10 = ((int)(tot_bottom_min_10 % 60));

                tot_bottom_hora_11 = tot_bottom_hora_11 + ((int)(tot_bottom_min_11 / 60));
                tot_bottom_min_11 = ((int)(tot_bottom_min_11 % 60));

                tot_bottom_hora_12 = tot_bottom_hora_12 + ((int)(tot_bottom_min_12 / 60));
                tot_bottom_min_12 = ((int)(tot_bottom_min_12 % 60));

                tot_bottom_hora_G = tot_bottom_hora_1 + tot_bottom_hora_2 + tot_bottom_hora_3 + tot_bottom_hora_4 + tot_bottom_hora_5 + tot_bottom_hora_6 + tot_bottom_hora_7 + tot_bottom_hora_8 + tot_bottom_hora_9 + tot_bottom_hora_10 + tot_bottom_hora_11 + tot_bottom_hora_12;
                tot_bottom_min_G = tot_bottom_min_1 + tot_bottom_min_2 + tot_bottom_min_3 + tot_bottom_min_4 + tot_bottom_min_5 + tot_bottom_min_6 + tot_bottom_min_7 + tot_bottom_min_8 + tot_bottom_min_9 + tot_bottom_min_10 + tot_bottom_min_11 + tot_bottom_min_12;

                tot_bottom_hora_G = tot_bottom_hora_G + ((int)(tot_bottom_min_G / 60));
                tot_bottom_min_G = ((int)(tot_bottom_min_G % 60));


                if (cont_ene == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_1.ToString() + ":" + tot_bottom_min_1.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_feb == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_2.ToString() + ":" + tot_bottom_min_2.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_mar == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_3.ToString() + ":" + tot_bottom_min_3.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_abr == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_4.ToString() + ":" + tot_bottom_min_4.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_may == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_5.ToString() + ":" + tot_bottom_min_5.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_jun == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_6.ToString() + ":" + tot_bottom_min_6.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_jul == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_7.ToString() + ":" + tot_bottom_min_7.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_ago == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_8.ToString() + ":" + tot_bottom_min_8.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_set == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_9.ToString() + ":" + tot_bottom_min_9.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_oct == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_10.ToString() + ":" + tot_bottom_min_10.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_nov == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_11.ToString() + ":" + tot_bottom_min_11.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }
                if (cont_dic == 0)
                {
                    strTableBody.Append("<td style='text-align: right;'></td>");
                }
                else
                {
                    strTableBody.Append("<td style='text-align: right;'> " + tot_bottom_hora_12.ToString() + ":" + tot_bottom_min_12.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                }

                strTableBody.Append("<td style='text-align: right;'><b> " + tot_bottom_hora_G.ToString() + ":" + tot_bottom_min_G.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("</tr>");



                strTable.Append(strTableBody.ToString());

                strTableBody.Clear();

                cont++;
            }

            //MANEJAR EL RESUMEN DEL REPORTE

            tot_bottom_hora_TG1 = tot_bottom_hora_TG1 + ((int)(tot_bottom_min_TG1 / 60));
            tot_bottom_min_TG1 = ((int)(tot_bottom_min_TG1 % 60));

            tot_bottom_hora_TG2 = tot_bottom_hora_TG2 + ((int)(tot_bottom_min_TG2 / 60));
            tot_bottom_min_TG2 = ((int)(tot_bottom_min_TG2 % 60));

            tot_bottom_hora_TG3 = tot_bottom_hora_TG3 + ((int)(tot_bottom_min_TG3 / 60));
            tot_bottom_min_TG3 = ((int)(tot_bottom_min_TG3 % 60));

            tot_bottom_hora_TG4 = tot_bottom_hora_TG4 + ((int)(tot_bottom_min_TG4 / 60));
            tot_bottom_min_TG4 = ((int)(tot_bottom_min_TG4 % 60));

            tot_bottom_hora_TG5 = tot_bottom_hora_TG5 + ((int)(tot_bottom_min_TG5 / 60));
            tot_bottom_min_TG5 = ((int)(tot_bottom_min_TG5 % 60));

            tot_bottom_hora_TG6 = tot_bottom_hora_TG6 + ((int)(tot_bottom_min_TG6 / 60));
            tot_bottom_min_TG6 = ((int)(tot_bottom_min_TG6 % 60));

            tot_bottom_hora_TG7 = tot_bottom_hora_TG7 + ((int)(tot_bottom_min_TG7 / 60));
            tot_bottom_min_TG7 = ((int)(tot_bottom_min_TG7 % 60));

            tot_bottom_hora_TG8 = tot_bottom_hora_TG8 + ((int)(tot_bottom_min_TG8 / 60));
            tot_bottom_min_TG8 = ((int)(tot_bottom_min_TG8 % 60));

            tot_bottom_hora_TG9 = tot_bottom_hora_TG9 + ((int)(tot_bottom_min_TG9 / 60));
            tot_bottom_min_TG9 = ((int)(tot_bottom_min_TG9 % 60));

            tot_bottom_hora_TG10 = tot_bottom_hora_TG10 + ((int)(tot_bottom_min_TG10 / 60));
            tot_bottom_min_TG10 = ((int)(tot_bottom_min_TG10 % 60));

            tot_bottom_hora_TG11 = tot_bottom_hora_TG11 + ((int)(tot_bottom_min_TG11 / 60));
            tot_bottom_min_TG11 = ((int)(tot_bottom_min_TG11 % 60));

            tot_bottom_hora_TG12 = tot_bottom_hora_TG12 + ((int)(tot_bottom_min_TG12 / 60));
            tot_bottom_min_TG12 = ((int)(tot_bottom_min_TG12 % 60));

            tot_bottom_hora_TG = tot_bottom_hora_TG1 + tot_bottom_hora_TG2 + tot_bottom_hora_TG3 + tot_bottom_hora_TG4 + tot_bottom_hora_TG5 + tot_bottom_hora_TG6 + tot_bottom_hora_TG7 + tot_bottom_hora_TG8 + tot_bottom_hora_TG9 + tot_bottom_hora_TG10 + tot_bottom_hora_TG11 + tot_bottom_hora_TG12;
            tot_bottom_min_TG = tot_bottom_min_TG1 + tot_bottom_min_TG2 + tot_bottom_min_TG3 + tot_bottom_min_TG4 + tot_bottom_min_TG5 + tot_bottom_min_TG6 + tot_bottom_min_TG7 + tot_bottom_min_TG8 + tot_bottom_min_TG9 + tot_bottom_min_TG10 + tot_bottom_min_TG11 + tot_bottom_min_TG12;

            tot_bottom_hora_TG = tot_bottom_hora_TG + ((int)(tot_bottom_min_TG / 60));
            tot_bottom_min_TG = ((int)(tot_bottom_min_TG % 60));

            strTableBody.Append("<tr>");
            strTableBody.Append("<td colspan='2' style='text-align: right;'><b>TOTAL</b></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG1.ToString() + ":" + tot_bottom_min_TG1.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG2.ToString() + ":" + tot_bottom_min_TG2.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG3.ToString() + ":" + tot_bottom_min_TG3.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG4.ToString() + ":" + tot_bottom_min_TG4.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG5.ToString() + ":" + tot_bottom_min_TG5.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG6.ToString() + ":" + tot_bottom_min_TG6.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG7.ToString() + ":" + tot_bottom_min_TG7.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG8.ToString() + ":" + tot_bottom_min_TG8.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG9.ToString() + ":" + tot_bottom_min_TG9.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG10.ToString() + ":" + tot_bottom_min_TG10.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG11.ToString() + ":" + tot_bottom_min_TG11.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG12.ToString() + ":" + tot_bottom_min_TG12.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("<td style='text-align: right;'><b>" + tot_bottom_hora_TG.ToString() + ":" + tot_bottom_min_TG.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");
            strTableBody.Append("</tr>");

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");

            strTable.Append("</div>");

            strTable.Append("</body>");

            strTable.Append("</html>");

            return strTable;
        }

        //MOTOR
        //2.3
        public StringBuilder rpt_EstadisticodHorasMotorAeronaveView(string Id_Persona_Juridica, string Id_Anio)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();

            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_rpt_parte_horas_motor(Id_Persona_Juridica, Id_Anio);


            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("RESUMEN DEL CUADRO ESTADISTICO DE PARTE MENSUAL DE MOTOR DE AERONAVES <br> HORAS DE VUELO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION);
            strTableHeader.Append("</h4>");
            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'>");

            strTable.Append("<table border=1  style='width:1070px;' style='font-size:11px;'>");

            strTableCabeza.Append("<tr style='background-color:#F5D0A9' >");
            strTableCabeza.Append("<td style='width:50px;text-align: center; '><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td style='width:270px;text-align: center; '><b>COMPAÑIA</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>MATRICULA</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>NUMERO SERIE</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>POSICION</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ENE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>FEB</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ABR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAY</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUN</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUL</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>AGO</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>SET</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>OCT</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>NOV</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>DIC</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append(strTableCabeza.ToString());

            int cont = 1;
            int reg_mes = 0;
            int tot_hora = 0;
            int tot_min = 0;
            int total_hora = 0;
            int total_minuto = 0;
            int total_foot_hora = 0;
            int total_foot_minuto = 0;
            int t_foot_hora = 0;
            int t_foot_minuto = 0;

            foreach (var objMotor in T_Genm_Plan_Vigilancia.l_Genm_Motor_Aeronave_Pa)
            {
                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='text-align: center;'>" + cont.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + objMotor.RAZON_SOCIAL + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objMotor.MATRICULA + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objMotor.NUMERO_SERIE + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objMotor.DESCRIPCION_POSICION + "</td>");

                total_hora = 0;
                total_minuto = 0;

                foreach (var itemMes in T_Genm_Plan_Vigilancia.l_TMae_Mes)
                {

                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == objMotor.ID_PERSONA_JURIDICA && p.MATRICULA == objMotor.MATRICULA && p.ITEM == objMotor.ITEM && p.DESCRIPCION_POSICION == objMotor.DESCRIPCION_POSICION && p.NUMERO_SERIE == objMotor.NUMERO_SERIE && p.MES == itemMes.ID_MES).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td style='text-align: right;'></td>");
                    }
                    else
                    {
                        tot_hora = DataUtil.ObjectToIntTryParse(T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == objMotor.ID_PERSONA_JURIDICA && p.MATRICULA == objMotor.MATRICULA && p.ITEM == objMotor.ITEM && p.DESCRIPCION_POSICION == objMotor.DESCRIPCION_POSICION && p.NUMERO_SERIE == objMotor.NUMERO_SERIE && p.MES == itemMes.ID_MES).First().HORA_MES_HORA);
                        tot_min = DataUtil.ObjectToIntTryParse(T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == objMotor.ID_PERSONA_JURIDICA && p.MATRICULA == objMotor.MATRICULA && p.ITEM == objMotor.ITEM && p.DESCRIPCION_POSICION == objMotor.DESCRIPCION_POSICION && p.NUMERO_SERIE == objMotor.NUMERO_SERIE && p.MES == itemMes.ID_MES).First().HORA_MES_MINUTO);
                        strTableBody.Append("<td style='text-align: right;'> " + tot_hora.ToString() + ":" + tot_min.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                        total_hora = total_hora + tot_hora;
                        total_minuto = total_minuto + tot_min;
                    }



                }

                total_hora = total_hora + ((int)(total_minuto / 60));
                total_minuto = ((int)(total_minuto % 60));

                strTableBody.Append("<td style='text-align: right;'><b>" + total_hora.ToString() + ":" + total_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");


                strTableBody.Append("</tr>");

                strTable.Append(strTableBody.ToString());

                strTableBody.Clear();

                cont++;
            }

            strTableFooter.Append("<tr>");
            strTableFooter.Append("<td colspan='5' style='text-align: right;'><b>TOTAL</b></td>");

            foreach (var itemMes in T_Genm_Plan_Vigilancia.l_TMae_Mes)
            {
                total_foot_hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.MES == itemMes.ID_MES).Sum(p => p.HORA_MES_HORA);
                total_foot_minuto = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.MES == itemMes.ID_MES).Sum(p => p.HORA_MES_MINUTO);

                total_foot_hora = total_foot_hora + ((int)(total_foot_minuto / 60));
                total_foot_minuto = ((int)(total_foot_minuto % 60));

                strTableFooter.Append("<td style='text-align: right;'><b>" + total_foot_hora.ToString() + ":" + total_foot_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

                t_foot_hora = t_foot_hora + total_foot_hora;
                t_foot_minuto = t_foot_minuto + total_foot_minuto;
            }

            t_foot_hora = t_foot_hora + ((int)(t_foot_minuto / 60));
            t_foot_minuto = ((int)(t_foot_minuto % 60));

            strTableFooter.Append("<td style='text-align: right;'><b>" + t_foot_hora.ToString() + ":" + t_foot_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

            strTableFooter.Append("</tr>");

            strTable.Append(strTableFooter.ToString());

            strTable.Append("</table>");

            strTable.Append("</div>");

            strTable.Append("</body>");

            strTable.Append("</html>");

            return strTable;

        }
        //exportar 2.1
        public StringBuilder rpt_ParteMensualMotor(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();


            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().rpt_ParteMensualMotor(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parte Mensual de Motores</title>");
            strTable.Append("</head>");
            strTable.Append("<style>table {border: 2px solid #000000;}td {border-color: #E6E6E6;}</style>");
            strTable.Append("<body>");

            strTableHeader.Append("<h3 style='font-family: Arial;text-align: center;'>");
            strTableHeader.Append("PARTE MENSUAL DE MOTORES</h3><h4 style='font-family: Arial; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION + " / MES : " + T_Genm_Plan_Vigilancia.l_TMae_Mes.Where(P => P.ID_MES == Convert.ToInt32(Id_Mes)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>"+Str_TipoAeronave+"</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow;'>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td width='300px;' rowspan='2' style='width:300px;text-align: center;'><b>COMPAÑIAS</b></td>");
            strTableCabeza.Append("<td width='70px;' rowspan='2' style='width:70px;text-align: center;'><b>MATRICULA</b></td>");
            strTableCabeza.Append("<td width='250px;' coslpan='2' colspan='2'  style='width:250px;text-align: center;'><b>MOTORES</b></td>");
            strTableCabeza.Append("<td width='30px;' rowspan='2' style='width:30px;text-align: center;'><b>POS</b></td>");
            strTableCabeza.Append("<td width='100px;' rowspan='2' style='width:100px;text-align: center;'><b>Nro DE SERIE DEL MOTOR</b></td>");
            strTableCabeza.Append("<td width='100px;' rowspan='2' style='width:100px;text-align: center;'><b>ESTADO DEL MOTOR</b></td>");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>H/C</b></td>");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>PROP.<br>(ACTUAL)</b></td>");
            strTableCabeza.Append("<td width='510px;' colspan='9'style='width:510px;text-align: center;'><b>HORAS (H) / CICLOS (C)</b></td>");
            strTableCabeza.Append("</tr>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='150px;' style='width:150px;text-align: center;'><b>MARCA</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>MODELO</b></td>");

            strTableCabeza.Append("<td width='60px;' style='width:60px;text-align: center;'><b>FECHA U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GRAL ANTERIOR</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>EN EL MES</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GENERAL</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>LIMITE Overhault</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DESDE EL ULTIMO OVER</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DISPONIBLIDAD OPERAR.</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>OBSERVACIONES</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append("<table width='1700px;' style='font-size:11px;'>");
            strTable.Append(strTableCabeza.ToString());

            //int registros;

            string color_empresa = "";

            foreach (T_GENM_PARTE_MOTOR_PA obj_parte_motor_aeronave_pa in T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA)
            {

                color_empresa = "#FFFFFF";


                /*
                List<T_GENM_PARTE_MOTOR_PA> obj_parte_motor = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == obj_tegnm_motor_aeronave_pa.ID_PERSONA_JURIDICA
                    //&& p.ID_AERONAVE_PA==obj_tegnm_motor_aeronave_pa.ID_AERONAVE_PA
                                                                                                                && p.CONTREGISTRO == obj_tegnm_motor_aeronave_pa.CONTREGISTRO
                    //&& p.ID_MOTOR_AERONAVE_PA==obj_tegnm_motor_aeronave_pa.ID_MOTOR_AERONAVE_PA
                                                                                                                && p.XITEM == obj_tegnm_motor_aeronave_pa.XITEM).ToList();
                //registros = obj_parte_motor.Count();
                */


                strTableBody.Append("<tr style='background-color:" + color_empresa + "'>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.ROWN.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + obj_parte_motor_aeronave_pa.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.MATRICULA.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.DESCRIPCION_FABRICANTE.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.DESCRIPCION_MODELO.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XITEM.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.NUMERO_SERIE.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                /*
                if (registros == 0)
                {
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                }
                else
                {
                 * */
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XTIPO_SITUACION + "</td>");
                strTableBody.Append("<td style='text-align: center;'></td>");
                //MUESTRA PROPULSION DE MOTOR ACTUAL
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.ABREV_PROPULSION + "</td>");

                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XHORA_FECHA_TURM + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_GENERAL_ANT + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_MES + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_ACUMULADO + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HLIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HULTIMO_LIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HDISP_OPERACION + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.HORA_OBSERVACION + "" + obj_parte_motor_aeronave_pa.CICLO_OBSERVACION + "</td>");
                /*
            }
                */
                strTableBody.Append("</tr>");

            }

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");


            return strTable;
        }
        //2.1
        public StringBuilder rpt_ParteMensualMotorView(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string  Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();


            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().rpt_ParteMensualMotor(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parte Mensual de Motores</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h3 style='font-family: Arial;text-align: center;'>");
            strTableHeader.Append("PARTE MENSUAL DE MOTORES</h3><h4 style='font-family: Arial; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION + " / MES : " + T_Genm_Plan_Vigilancia.l_TMae_Mes.Where(P => P.ID_MES == Convert.ToInt32(Id_Mes)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>"+Str_TipoAeronave+"</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow;'>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td width='300px;' rowspan='2' style='width:300px;text-align: center;'><b>COMPAÑIAS</b></td>");
            strTableCabeza.Append("<td width='70px;' rowspan='2' style='width:70px;text-align: center;'><b>MATRICULA</b></td>");
            strTableCabeza.Append("<td width='250px;' coslpan='2' colspan='2'  style='width:250px;text-align: center;'><b>MOTORES</b></td>");
            strTableCabeza.Append("<td width='30px;' rowspan='2' style='width:30px;text-align: center;'><b>POS</b></td>");
            strTableCabeza.Append("<td width='100px;' rowspan='2' style='width:100px;text-align: center;'><b>Nro DE SERIE DEL MOTOR</b></td>");
            strTableCabeza.Append("<td width='100px;' rowspan='2' style='width:100px;text-align: center;'><b>ESTADO DEL MOTOR</b></td>");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>H/C</b></td>");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>PROP.<br>(ACTUAL)</b></td>");
            strTableCabeza.Append("<td width='510px;' colspan='9'style='width:510px;text-align: center;'><b>HORAS (H) / CICLOS (C)</b></td>");
            strTableCabeza.Append("</tr>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='150px;' style='width:150px;text-align: center;'><b>MARCA</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>MODELO</b></td>");

            strTableCabeza.Append("<td width='60px;' style='width:60px;text-align: center;'><b>FECHA U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GRAL ANTERIOR</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>EN EL MES</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GENERAL</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>LIMITE Overhault</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DESDE EL ULTIMO OVER</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DISPONIBLIDAD OPERAR.</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>OBSERVACIONES</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append("<table border=1 width='1700px;' style='font-size:11px;'>");
            strTable.Append(strTableCabeza.ToString());

            //int registros;

            string color_empresa = "";

            foreach (T_GENM_PARTE_MOTOR_PA obj_parte_motor_aeronave_pa in T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA)
            {

                color_empresa = "#FFFFFF";


                /*
                List<T_GENM_PARTE_MOTOR_PA> obj_parte_motor = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == obj_tegnm_motor_aeronave_pa.ID_PERSONA_JURIDICA
                    //&& p.ID_AERONAVE_PA==obj_tegnm_motor_aeronave_pa.ID_AERONAVE_PA
                                                                                                                && p.CONTREGISTRO == obj_tegnm_motor_aeronave_pa.CONTREGISTRO
                    //&& p.ID_MOTOR_AERONAVE_PA==obj_tegnm_motor_aeronave_pa.ID_MOTOR_AERONAVE_PA
                                                                                                                && p.XITEM == obj_tegnm_motor_aeronave_pa.XITEM).ToList();
                //registros = obj_parte_motor.Count();
                */


                strTableBody.Append("<tr style='background-color:" + color_empresa + "'>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.ROWN.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + obj_parte_motor_aeronave_pa.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.MATRICULA.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.DESCRIPCION_FABRICANTE.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.DESCRIPCION_MODELO.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XITEM.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.NUMERO_SERIE.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");
                
                /*
                if (registros == 0)
                {
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                }
                else
                {
                 * */
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XTIPO_SITUACION + "</td>");
                    strTableBody.Append("<td style='text-align: center;'></td>");
                    //MUESTRA PROPULSION DE MOTOR ACTUAL
                    strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.ABREV_PROPULSION + "</td>");

                    strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XHORA_FECHA_TURM + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_GENERAL_ANT + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_MES + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_ACUMULADO + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HLIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HULTIMO_LIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HDISP_OPERACION + "<span style='color:#FFFFFF;'>.</span></td>");
                    strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.HORA_OBSERVACION + "" + obj_parte_motor_aeronave_pa.CICLO_OBSERVACION + "</td>");
                    /*
                }
                    */
                strTableBody.Append("</tr>");

            }

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");


            return strTable;
        }

        //2.2
        public StringBuilder rpt_EstadisticodHorasVueloXMotorView(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();

            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_EstadisticoHorasVueloXMotor(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }



            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("CUADRO ESTADISTICO DE PARTE MENSUAL DE MOTOR <br> HORAS DE VUELO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td style='width:50px;text-align: center; '><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>N° DE MATRICULA</b></td>");
            strTableCabeza.Append("<td style='width:150px;text-align:center; '><b>MARCA Y MODELO DE AERONAVE</b></td>");

            strTableCabeza.Append("<td style='width:100px;text-align: center; '><b>Nro DE SERIE DEL MOTOR</b></td>");
            strTableCabeza.Append("<td style='width:20px;text-align:center; '><b>POS</b></td>");

            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ENE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>FEB</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ABR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAY</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUN</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUL</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>AGO</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>SET</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>OCT</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>NOV</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>DIC</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");

            int cont = 0;
            int reg_mes;  
            int tot_hora = 0;
            int tot_min = 0;
            int total_hora = 0;
            int total_minuto = 0;
 

            foreach (var objAeronave in T_Genm_Plan_Vigilancia.l_Genm_Motor_Aeronave_Pa.GroupBy(p => new { p.ID_PERSONA_JURIDICA, p.RAZON_SOCIAL }).Select(g => g.First()).ToList())
            {
                cont = 1;
                strTableBody.Append("<div align='center'><b>" + objAeronave.RAZON_SOCIAL + "</b></div>");

                strTableBody.Append("<table border=1 style='width:1500px; font-size:11px;'>");
                strTableBody.Append(strTableCabeza.ToString());
                 

                foreach (var objMotor in T_Genm_Plan_Vigilancia.l_Genm_Motor_Aeronave_Pa.Where(p => p.ID_PERSONA_JURIDICA == objAeronave.ID_PERSONA_JURIDICA))
                {

                    strTableBody.Append("<tr>");
                    strTableBody.Append("<td style='text-align: center;'>" + cont.ToString() + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + objMotor.MATRICULA + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + objMotor.XMODELO_PA + "</td>");

                    strTableBody.Append("<td style='text-align: left;'>" + objMotor.NUMERO_SERIE + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + objMotor.DESCRIPCION_POSICION + "</td>");

                    total_hora = 0;
                    total_minuto = 0;

                    foreach (var itemMes in T_Genm_Plan_Vigilancia.l_TMae_Mes)
                    {

                        reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == objMotor.ID_PERSONA_JURIDICA && p.MATRICULA == objMotor.MATRICULA && p.ITEM == objMotor.ITEM && p.DESCRIPCION_POSICION == objMotor.DESCRIPCION_POSICION && p.NUMERO_SERIE == objMotor.NUMERO_SERIE && p.MES == itemMes.ID_MES).Count();
                        if (reg_mes == 0)
                        {
                            strTableBody.Append("<td></td>");
                        }
                        else
                        {
                            tot_hora = DataUtil.ObjectToIntTryParse(T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == objMotor.ID_PERSONA_JURIDICA && p.MATRICULA == objMotor.MATRICULA && p.ITEM == objMotor.ITEM && p.DESCRIPCION_POSICION == objMotor.DESCRIPCION_POSICION && p.NUMERO_SERIE == objMotor.NUMERO_SERIE && p.MES == itemMes.ID_MES).First().HORA_MES_HORA);
                            tot_min = DataUtil.ObjectToIntTryParse(T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == objMotor.ID_PERSONA_JURIDICA && p.MATRICULA == objMotor.MATRICULA && p.ITEM == objMotor.ITEM && p.DESCRIPCION_POSICION == objMotor.DESCRIPCION_POSICION && p.NUMERO_SERIE == objMotor.NUMERO_SERIE && p.MES == itemMes.ID_MES).First().HORA_MES_MINUTO);
                            strTableBody.Append("<td style='text-align: right;'> " + tot_hora.ToString() + ":" + tot_min.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                            total_hora = total_hora + tot_hora;
                            total_minuto = total_minuto + tot_min;
                        }



                    }

                    total_hora = total_hora + ((int)(total_minuto / 60));
                    total_minuto = ((int)(total_minuto % 60));


                    //CALCULAMOS EL TOTAL


                    strTableBody.Append("<td style='text-align: right;'><b>" + total_hora.ToString() + ":" + total_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

                    strTableBody.Append("</tr>");

                    cont++;
                }


                strTableBody.Append("<tr>");
                strTableBody.Append("<td colspan='5' style='text-align: right;'><b>TOTAL</b></td>");

                int total_foot_hora = 0;
                int total_foot_minuto = 0;
                int t_foot_hora = 0;
                int t_foot_minuto = 0;

                foreach (var itemMes in T_Genm_Plan_Vigilancia.l_TMae_Mes)
                {
                    total_foot_hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.MES == itemMes.ID_MES && p.ID_PERSONA_JURIDICA == objAeronave.ID_PERSONA_JURIDICA).Sum(p => p.HORA_MES_HORA);
                    total_foot_minuto = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.MES == itemMes.ID_MES && p.ID_PERSONA_JURIDICA == objAeronave.ID_PERSONA_JURIDICA).Sum(p => p.HORA_MES_MINUTO);

                    total_foot_hora = total_foot_hora + ((int)(total_foot_minuto / 60));
                    total_foot_minuto = ((int)(total_foot_minuto % 60));

                    strTableBody.Append("<td style='text-align: right;'><b>" + total_foot_hora.ToString() + ":" + total_foot_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

                    t_foot_hora = t_foot_hora + total_foot_hora;
                    t_foot_minuto = t_foot_minuto + total_foot_minuto;
                }

                t_foot_hora = t_foot_hora + ((int)(t_foot_minuto / 60));
                t_foot_minuto = ((int)(t_foot_minuto % 60));

                strTableBody.Append("<td style='text-align: right;'><b>" + t_foot_hora.ToString() + ":" + t_foot_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

                strTableBody.Append("</tr>");


                strTableBody.Append("</table><br><br>");

                strTable.Append(strTableBody.ToString());

                strTableBody.Clear();
            }

            strTable.Append("</div>");

            strTable.Append("</body>");

            strTable.Append("</html>");

            return strTable;

        }

        //HELICE
        public StringBuilder rpt_ParteMensualHelice(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();


            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().rpt_ParteMensualHelice(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parte Mensual de Hélices</title>");
            strTable.Append("</head>");
            strTable.Append("<style>table {border: 2px solid #000000;}td {border-color: #E6E6E6;}</style>");
            strTable.Append("<body>");

            strTableHeader.Append("<h3 style='font-family: Arial;text-align: center;'>");
            strTableHeader.Append("PARTE MENSUAL DE HÉLICES</h3><h4 style='font-family: Arial; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION + " / MES : " + T_Genm_Plan_Vigilancia.l_TMae_Mes.Where(P => P.ID_MES == Convert.ToInt32(Id_Mes)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow;'>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td width='300px;' rowspan='2' style='width:300px;text-align: center;'><b>COMPAÑIAS</b></td>");
            strTableCabeza.Append("<td width='70px;' rowspan='2' style='width:70px;text-align: center;'><b>MATRICULA</b></td>");
            strTableCabeza.Append("<td width='250px;' coslpan='2' colspan='2'  style='width:250px;text-align: center;'><b>HÉLICES</b></td>");
            strTableCabeza.Append("<td width='30px;' rowspan='2' style='width:30px;text-align: center;'><b>POS</b></td>");
            strTableCabeza.Append("<td width='100px;' rowspan='2' style='width:100px;text-align: center;'><b>Nro DE SERIE DE LA HÉLICE</b></td>");
            strTableCabeza.Append("<td width='100px;' rowspan='2' style='width:100px;text-align: center;'><b>ESTADO DE LA HÉLICE</b></td>");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>H/C</b></td>");
            strTableCabeza.Append("<td width='510px;' colspan='9'style='width:510px;text-align: center;'><b>HORAS (H) / CICLOS (C)</b></td>");
            strTableCabeza.Append("</tr>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='150px;' style='width:150px;text-align: center;'><b>MARCA</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>MODELO</b></td>");

            strTableCabeza.Append("<td width='60px;' style='width:60px;text-align: center;'><b>FECHA U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GRAL ANTERIOR</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>EN EL MES</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GENERAL</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>LIMITE Overhault</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DESDE EL ULTIMO OVER</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DISPONIBLIDAD OPERAR.</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>OBSERVACIONES</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append("<table width='1500px;' style='font-size:11px;'>");
            strTable.Append(strTableCabeza.ToString());

            //int registros;

            string color_empresa = "";

            foreach (T_GENM_PARTE_MOTOR_PA obj_parte_motor_aeronave_pa in T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA)
            {

                color_empresa = "#FFFFFF";


                /*
                List<T_GENM_PARTE_MOTOR_PA> obj_parte_motor = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == obj_tegnm_motor_aeronave_pa.ID_PERSONA_JURIDICA
                    //&& p.ID_AERONAVE_PA==obj_tegnm_motor_aeronave_pa.ID_AERONAVE_PA
                                                                                                                && p.CONTREGISTRO == obj_tegnm_motor_aeronave_pa.CONTREGISTRO
                    //&& p.ID_MOTOR_AERONAVE_PA==obj_tegnm_motor_aeronave_pa.ID_MOTOR_AERONAVE_PA
                                                                                                                && p.XITEM == obj_tegnm_motor_aeronave_pa.XITEM).ToList();
                //registros = obj_parte_motor.Count();
                */


                strTableBody.Append("<tr style='background-color:" + color_empresa + "'>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.ROWN.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + obj_parte_motor_aeronave_pa.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.MATRICULA.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.DESCRIPCION_FABRICANTE.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.DESCRIPCION_MODELO.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XITEM.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.NUMERO_SERIE.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                /*
                if (registros == 0)
                {
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                }
                else
                {
                 * */
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XTIPO_SITUACION + "</td>");
                strTableBody.Append("<td style='text-align: center;'></td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XHORA_FECHA_TURM + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_GENERAL_ANT + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_MES + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_ACUMULADO + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HLIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HULTIMO_LIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HDISP_OPERACION + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.HORA_OBSERVACION + "" + obj_parte_motor_aeronave_pa.CICLO_OBSERVACION + "</td>");
                /*
            }
                */
                strTableBody.Append("</tr>");

            }

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");


            return strTable;
        }

        public StringBuilder rpt_ParteMensualHeliceView(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();


            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().rpt_ParteMensualHelice(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parte Mensual de Hélices</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h3 style='font-family: Arial;text-align: center;'>");
            strTableHeader.Append("PARTE MENSUAL DE HÉLICES</h3><h4 style='font-family: Arial; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION + " / MES : " + T_Genm_Plan_Vigilancia.l_TMae_Mes.Where(P => P.ID_MES == Convert.ToInt32(Id_Mes)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow;'>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td width='300px;' rowspan='2' style='width:300px;text-align: center;'><b>COMPAÑIAS</b></td>");
            strTableCabeza.Append("<td width='70px;' rowspan='2' style='width:70px;text-align: center;'><b>MATRICULA</b></td>");
            strTableCabeza.Append("<td width='250px;' coslpan='2' colspan='2'  style='width:250px;text-align: center;'><b>HÉLICES</b></td>");
            strTableCabeza.Append("<td width='30px;' rowspan='2' style='width:30px;text-align: center;'><b>POS</b></td>");
            strTableCabeza.Append("<td width='100px;' rowspan='2' style='width:100px;text-align: center;'><b>Nro DE SERIE DE LA HÉLICE</b></td>");
            strTableCabeza.Append("<td width='100px;' rowspan='2' style='width:100px;text-align: center;'><b>ESTADO DE LA HÉLICE</b></td>");
            strTableCabeza.Append("<td width='50px;' rowspan='2' style='width:50px;text-align: center;'><b>H/C</b></td>");
            strTableCabeza.Append("<td width='510px;' colspan='9'style='width:510px;text-align: center;'><b>HORAS (H) / CICLOS (C)</b></td>");
            strTableCabeza.Append("</tr>");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td width='150px;' style='width:150px;text-align: center;'><b>MARCA</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>MODELO</b></td>");

            strTableCabeza.Append("<td width='60px;' style='width:60px;text-align: center;'><b>FECHA U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GRAL ANTERIOR</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>EN EL MES</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>TOTAL GENERAL</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>LIMITE Overhault</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>U.R.M.</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DESDE EL ULTIMO OVER</b></td>");
            strTableCabeza.Append("<td width='50px;' style='width:50px;text-align: center;'><b>DISPONIBLIDAD OPERAR.</b></td>");
            strTableCabeza.Append("<td width='100px;' style='width:100px;text-align: center;'><b>OBSERVACIONES</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append("<table border=1 width='1700px;' style='font-size:11px;'>");
            strTable.Append(strTableCabeza.ToString());

            //int registros;

            string color_empresa = "";

            foreach (T_GENM_PARTE_MOTOR_PA obj_parte_motor_aeronave_pa in T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA)
            {

                color_empresa = "#FFFFFF";


                /*
                List<T_GENM_PARTE_MOTOR_PA> obj_parte_motor = T_Genm_Plan_Vigilancia.l_Genm_Parte_Motor_PA.Where(p => p.ID_PERSONA_JURIDICA == obj_tegnm_motor_aeronave_pa.ID_PERSONA_JURIDICA
                    //&& p.ID_AERONAVE_PA==obj_tegnm_motor_aeronave_pa.ID_AERONAVE_PA
                                                                                                                && p.CONTREGISTRO == obj_tegnm_motor_aeronave_pa.CONTREGISTRO
                    //&& p.ID_MOTOR_AERONAVE_PA==obj_tegnm_motor_aeronave_pa.ID_MOTOR_AERONAVE_PA
                                                                                                                && p.XITEM == obj_tegnm_motor_aeronave_pa.XITEM).ToList();
                //registros = obj_parte_motor.Count();
                */


                strTableBody.Append("<tr style='background-color:" + color_empresa + "'>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.ROWN.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + obj_parte_motor_aeronave_pa.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.MATRICULA.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.DESCRIPCION_FABRICANTE.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.DESCRIPCION_MODELO.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XITEM.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.NUMERO_SERIE.ToString() + "<span style='color:#FFFFFF;'>.</span></td>");

                /*
                if (registros == 0)
                {
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                    strTableBody.Append("<td></td>");
                }
                else
                {
                 * */
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XTIPO_SITUACION + "</td>");
                strTableBody.Append("<td style='text-align: center;'></td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.XHORA_FECHA_TURM + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_GENERAL_ANT + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_MES + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HTOTAL_ACUMULADO + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HLIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HULTIMO_LIMITE_OVERHAUL + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: right;'>" + obj_parte_motor_aeronave_pa.HDISP_OPERACION + "<span style='color:#FFFFFF;'>.</span></td>");
                strTableBody.Append("<td style='text-align: center;'>" + obj_parte_motor_aeronave_pa.HORA_OBSERVACION + "" + obj_parte_motor_aeronave_pa.CICLO_OBSERVACION + "</td>");
                /*
            }
                */
                strTableBody.Append("</tr>");

            }

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");


            return strTable;
        }

        public StringBuilder rpt_EstadisticodHorasHeliceAeronaveView(string Id_Persona_Juridica, string Id_Anio)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();

            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();

            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_rpt_parte_horas_helice(Id_Persona_Juridica, Id_Anio);


            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("RESUMEN DEL CUADRO ESTADISTICO DE PARTE MENSUAL DE HÉLICE DE AERONAVES <br> HORAS DE VUELO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION);
            strTableHeader.Append("</h4>");
            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'>");

            strTable.Append("<table border=1  style='width:1070px;' style='font-size:11px;'>");

            strTableCabeza.Append("<tr style='background-color:#F5D0A9' >");
            strTableCabeza.Append("<td style='width:50px;text-align: center; '><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td style='width:270px;text-align: center; '><b>COMPAÑIA</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>MATRICULA</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>NUMERO SERIE</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>POSICION</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ENE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>FEB</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ABR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAY</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUN</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUL</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>AGO</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>SET</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>OCT</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>NOV</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>DIC</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append(strTableCabeza.ToString());

            int cont = 1;
            int reg_mes = 0;
            int tot_hora = 0;
            int tot_min = 0;
            int total_hora = 0;
            int total_minuto = 0;
            int total_foot_hora = 0;
            int total_foot_minuto = 0;
            int t_foot_hora = 0;
            int t_foot_minuto = 0;

            foreach (var objHelice in T_Genm_Plan_Vigilancia.l_Genm_Helice)
            {
                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='text-align: center;'>" + cont.ToString() + "</td>");
                strTableBody.Append("<td style='text-align: left;'>" + objHelice.RAZON_SOCIAL + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objHelice.MATRICULA + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objHelice.NUMERO_SERIE + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objHelice.DESCRIPCION_POSICION + "</td>");

                total_hora = 0;
                total_minuto = 0;

                foreach (var itemMes in T_Genm_Plan_Vigilancia.l_TMae_Mes)
                {

                    reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.ID_PERSONA_JURIDICA == objHelice.ID_PERSONA_JURIDICA && p.MATRICULA == objHelice.MATRICULA && p.ITEM == objHelice.ITEM && p.DESCRIPCION_POSICION == objHelice.DESCRIPCION_POSICION && p.NUMERO_SERIE == objHelice.NUMERO_SERIE && p.MES == itemMes.ID_MES).Count();
                    if (reg_mes == 0)
                    {
                        strTableBody.Append("<td style='text-align: right;'></td>");
                    }
                    else
                    {
                        tot_hora = Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.ID_PERSONA_JURIDICA == objHelice.ID_PERSONA_JURIDICA && p.MATRICULA == objHelice.MATRICULA && p.ITEM == objHelice.ITEM && p.DESCRIPCION_POSICION == objHelice.DESCRIPCION_POSICION && p.NUMERO_SERIE == objHelice.NUMERO_SERIE && p.MES == itemMes.ID_MES).First().HORA_MES_HORA);
                        tot_min = Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.ID_PERSONA_JURIDICA == objHelice.ID_PERSONA_JURIDICA && p.MATRICULA == objHelice.MATRICULA && p.ITEM == objHelice.ITEM && p.DESCRIPCION_POSICION == objHelice.DESCRIPCION_POSICION && p.NUMERO_SERIE == objHelice.NUMERO_SERIE && p.MES == itemMes.ID_MES).First().HORA_MES_MINUTO);
                        strTableBody.Append("<td style='text-align: right;'> " + tot_hora.ToString() + ":" + tot_min.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                        total_hora = total_hora + tot_hora;
                        total_minuto = total_minuto + tot_min;
                    }



                }

                total_hora = total_hora + ((int)(total_minuto / 60));
                total_minuto = ((int)(total_minuto % 60));

                strTableBody.Append("<td style='text-align: right;'><b>" + total_hora.ToString() + ":" + total_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");


                strTableBody.Append("</tr>");

                strTable.Append(strTableBody.ToString());

                strTableBody.Clear();

                cont++;
            }

            strTableFooter.Append("<tr>");
            strTableFooter.Append("<td colspan='5' style='text-align: right;'><b>TOTAL</b></td>");

            foreach (var itemMes in T_Genm_Plan_Vigilancia.l_TMae_Mes)
            {
                total_foot_hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.MES == itemMes.ID_MES).Sum(p => p.HORA_MES_HORA);
                total_foot_minuto = T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.MES == itemMes.ID_MES).Sum(p => p.HORA_MES_MINUTO);

                total_foot_hora = total_foot_hora + ((int)(total_foot_minuto / 60));
                total_foot_minuto = ((int)(total_foot_minuto % 60));

                strTableFooter.Append("<td style='text-align: right;'><b>" + total_foot_hora.ToString() + ":" + total_foot_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

                t_foot_hora = t_foot_hora + total_foot_hora;
                t_foot_minuto = t_foot_minuto + total_foot_minuto;
            }

            t_foot_hora = t_foot_hora + ((int)(t_foot_minuto / 60));
            t_foot_minuto = ((int)(t_foot_minuto % 60));

            strTableFooter.Append("<td style='text-align: right;'><b>" + t_foot_hora.ToString() + ":" + t_foot_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

            strTableFooter.Append("</tr>");

            strTable.Append(strTableFooter.ToString());

            strTable.Append("</table>");

            strTable.Append("</div>");

            strTable.Append("</body>");

            strTable.Append("</html>");

            return strTable;

        }

        //3.2
        public StringBuilder rpt_EstadisticodHorasVueloXHeliceView(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();
            StringBuilder strTableCabeza = new StringBuilder();
            StringBuilder strTable = new StringBuilder();

            T_GEND_AERONAVE_PA_BANDEJA T_Genm_Plan_Vigilancia = new T_GEND_AERONAVE_PA_BANDEJA_DA().prd_EstadisticoHorasVueloXHelice(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave);

            string Str_TipoAeronave = "";

            if (DataUtil.NullString(Id_TipoAeronave).Trim() != "0")
            {
                List<T_MAE_TIPO_AERONAVE_PA> l_MAE_TIPO_AERONAVE_PA = new T_MAE_TIPO_AERONAVE_PA_LN().prd_pagina_tipo_aeronave_pa("", 1, 999);
                var array = Id_TipoAeronave.Split(',');
                foreach (var item in array)
                {
                    Str_TipoAeronave = Str_TipoAeronave + l_MAE_TIPO_AERONAVE_PA.Where(p => p.XTIPOAERONAVEPA == CShrapEncryption.EncryptString(item, VariablesWeb.AuthKey)).First().DESCRIPCION + ", ";
                }
                Str_TipoAeronave = "(" + Str_TipoAeronave.Substring(0, Str_TipoAeronave.Trim().Length - 1) + ")";
            }
             
            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("CUADRO ESTADISTICO DE PARTE MENSUAL DE HÉLICE <br> HORAS DE VUELO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + T_Genm_Plan_Vigilancia.l_TMae_Anio.Where(P => P.ID_ANO == Convert.ToInt32(Id_Anio)).First().DESCRIPCION);
            strTableHeader.Append("</h4><h5>" + Str_TipoAeronave + "</h5>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'");

            strTableCabeza.Append("<tr style='background-color:#E0F8F7' >");
            strTableCabeza.Append("<td style='width:50px;text-align: center; '><b>N° ORD.</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>N° DE MATRICULA</b></td>");
            strTableCabeza.Append("<td style='width:150px;text-align:center; '><b>MARCA Y MODELO DE AERONAVE</b></td>");

            strTableCabeza.Append("<td style='width:100px;text-align: center; '><b>Nro DE SERIE DE LA HÉLICE</b></td>");
            //strTableCabeza.Append("<td style='width:100px;text-align: center; '><b>MARCA Y MODELO DE HÉLICE</b></td>"); 
            strTableCabeza.Append("<td style='width:20px;text-align:center; '><b>POS</b></td>");

            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ENE</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>FEB</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>ABR</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>MAY</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUN</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>JUL</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>AGO</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>SET</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>OCT</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>NOV</b></td>");
            strTableCabeza.Append("<td style='width:60px;text-align: center; '><b>DIC</b></td>");
            strTableCabeza.Append("<td style='width:70px;text-align: center; '><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");

            int cont = 0;
            int reg_mes;
            int tot_hora = 0;
            int tot_min = 0;
            int total_hora = 0;
            int total_minuto = 0;
    
            foreach (var objAeronave in T_Genm_Plan_Vigilancia.l_Genm_Helice.GroupBy(p => new { p.ID_PERSONA_JURIDICA, p.RAZON_SOCIAL }).Select(g => g.First()).ToList())
            {
                cont = 1;
                strTableBody.Append("<div align='center'><b>" + objAeronave.RAZON_SOCIAL + "</b></div>");

                strTableBody.Append("<table border=1 style='width:1500px; font-size:11px;'>");
                strTableBody.Append(strTableCabeza.ToString());
                 
                foreach (var objHelice in T_Genm_Plan_Vigilancia.l_Genm_Helice.Where(p => p.ID_PERSONA_JURIDICA == objAeronave.ID_PERSONA_JURIDICA))
                {

                    strTableBody.Append("<tr>");
                    strTableBody.Append("<td style='text-align: center;'>" + cont.ToString() + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + objHelice.MATRICULA + "</td>");
                    strTableBody.Append("<td style='text-align: left;'>" + objHelice.XMODELO_PA + "</td>"); 
                    strTableBody.Append("<td style='text-align: left;'>" + objHelice.NUMERO_SERIE + "</td>");
                    //strTableBody.Append("<td style='text-align: center;'>" + objHelice.DESCRIPCION_FABRICANTE.ToString() + " " + objHelice.DESCRIPCION_MODELO.ToString() +  "</td>"); 
                    strTableBody.Append("<td style='text-align: left;'>" + objHelice.DESCRIPCION_POSICION + "</td>");


                    total_hora = 0;
                    total_minuto = 0;

                    foreach (var itemMes in T_Genm_Plan_Vigilancia.l_TMae_Mes)
                    {

                        reg_mes = T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.ID_PERSONA_JURIDICA == objHelice.ID_PERSONA_JURIDICA && p.MATRICULA == objHelice.MATRICULA && p.ITEM == objHelice.ITEM && p.DESCRIPCION_POSICION == objHelice.DESCRIPCION_POSICION && p.NUMERO_SERIE == objHelice.NUMERO_SERIE && p.MES == itemMes.ID_MES).Count();
                        if (reg_mes == 0)
                        {
                            strTableBody.Append("<td style='text-align: right;'></td>");
                        }
                        else
                        {
                            tot_hora = Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.ID_PERSONA_JURIDICA == objHelice.ID_PERSONA_JURIDICA && p.MATRICULA == objHelice.MATRICULA && p.ITEM == objHelice.ITEM && p.DESCRIPCION_POSICION == objHelice.DESCRIPCION_POSICION && p.NUMERO_SERIE == objHelice.NUMERO_SERIE && p.MES == itemMes.ID_MES).First().HORA_MES_HORA);
                            tot_min = Convert.ToInt32(T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.ID_PERSONA_JURIDICA == objHelice.ID_PERSONA_JURIDICA && p.MATRICULA == objHelice.MATRICULA && p.ITEM == objHelice.ITEM && p.DESCRIPCION_POSICION == objHelice.DESCRIPCION_POSICION && p.NUMERO_SERIE == objHelice.NUMERO_SERIE && p.MES == itemMes.ID_MES).First().HORA_MES_MINUTO);
                            strTableBody.Append("<td style='text-align: right;'> " + tot_hora.ToString() + ":" + tot_min.ToString().PadLeft(2, '0') + " <span style='color:#FFFFFF;'>.</span></td>");
                            total_hora = total_hora + tot_hora;
                            total_minuto = total_minuto + tot_min;
                        } 

                    }

                    total_hora = total_hora + ((int)(total_minuto / 60));
                    total_minuto = ((int)(total_minuto % 60));
                     
                    //CALCULAMOS EL TOTAL 
                    strTableBody.Append("<td style='text-align: right;'><b>" + total_hora.ToString() + ":" + total_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>"); 
                    strTableBody.Append("</tr>");

                    cont++;
                }
                 
                strTableBody.Append("<tr>");
                strTableBody.Append("<td colspan='5' style='text-align: right;'><b>TOTAL</b></td>");

                int total_foot_hora = 0;
                int total_foot_minuto = 0;
                int t_foot_hora = 0;
                int t_foot_minuto = 0;

                foreach (var itemMes in T_Genm_Plan_Vigilancia.l_TMae_Mes)
                {
                    total_foot_hora = T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.MES == itemMes.ID_MES && p.ID_PERSONA_JURIDICA == objAeronave.ID_PERSONA_JURIDICA).Sum(p => p.HORA_MES_HORA);
                    total_foot_minuto = T_Genm_Plan_Vigilancia.l_Genm_Parte_Helice_PA.Where(p => p.MES == itemMes.ID_MES && p.ID_PERSONA_JURIDICA == objAeronave.ID_PERSONA_JURIDICA).Sum(p => p.HORA_MES_MINUTO);

                    total_foot_hora = total_foot_hora + ((int)(total_foot_minuto / 60));
                    total_foot_minuto = ((int)(total_foot_minuto % 60));

                    strTableBody.Append("<td style='text-align: right;'><b>" + total_foot_hora.ToString() + ":" + total_foot_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>");

                    t_foot_hora = t_foot_hora + total_foot_hora;
                    t_foot_minuto = t_foot_minuto + total_foot_minuto;
                }
                 
                t_foot_hora = t_foot_hora + ((int)(t_foot_minuto / 60));
                t_foot_minuto = ((int)(t_foot_minuto % 60));

                strTableBody.Append("<td style='text-align: right;'><b>" + t_foot_hora.ToString() + ":" + t_foot_minuto.ToString().PadLeft(2, '0') + "</b><span style='color:#FFFFFF;'>.</span></td>"); 
                strTableBody.Append("</tr>"); 
                strTableBody.Append("</table><br><br>");  
                strTable.Append(strTableBody.ToString()); 
                strTableBody.Clear();
            }

            strTable.Append("</div>");

            strTable.Append("</body>");

            strTable.Append("</html>");

            return strTable;
        }
    }
}

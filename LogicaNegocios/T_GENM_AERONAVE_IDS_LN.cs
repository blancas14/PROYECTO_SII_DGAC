using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_AERONAVE_IDS_LN
    {
        public StringBuilder prd_list_motor(List<T_GENM_MOTOR_AERONAVE_IDS> l_t_genm_motor, List<T_GEND_POSICION_MOTOR_PA> l_mae_posicion_motor, List<T_GENM_FABRICANTE_PA> l_genm_fabricante, List<T_GENM_MODELO_PA> l_genm_modelo)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            strTable.Append("<table class='table table-striped table-bordered table-hover table-condensed' id='tblMotor' >");

            strTable.Append("<tr>");

            strTable.Append("<th colspan='5' style='text-align: center;' >");
            strTable.Append("MOTOR");
            strTable.Append("</th>");

            strTable.Append("<th colspan='3' style='text-align: center;' >");
            strTable.Append("TSN");
            strTable.Append("</th>");

            strTable.Append("<th colspan='3' style='text-align: center;' >");
            strTable.Append("TSO");
            strTable.Append("</th>");

            strTable.Append("<th rowspan='2' style='text-align: center;' >");
            strTable.Append("Acciones");
            strTable.Append("</th>");

            strTable.Append("</tr>");

            strTable.Append("<tr>");

            strTable.Append("<th style='text-align: center;display:none;' >");
            strTable.Append("XID_MOTOR");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Item");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Posición");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Número Serie");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 200px;' >");
            strTable.Append("Fabricante");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 200px;' >");
            strTable.Append("Modelo");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Ciclo");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Ciclo");
            strTable.Append("</th>");


            strTable.Append("</tr>");

            
            int cont = 0;

            foreach (T_GENM_MOTOR_AERONAVE_IDS objMotor in l_t_genm_motor)
            {
                cont = cont + 1;

                strTableBody.Append("<tr class='recorrerfila' id='filaMotor_" + cont + "' identificador='" + cont + "'  >");

                strTableBody.Append("<td style='display:none;'>");
                strTableBody.Append("<input type='text' class='form-control' id='XID_MOTOR_AERONAVE_IDS_" + cont + "' name='XID_MOTOR_AERONAVE_IDS_" + cont + "' value='" + objMotor.XID_MOTOR_AERONAVE_IDS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td style='text-align: center;'>");
                strTableBody.Append(cont);
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micomboposmot sltchangeposmot_" + cont + "' id='ID_POSICION_MOTOR_" + cont + "' name='ID_POSICION_MOTOR_" + cont + "' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");
                
                foreach (T_GEND_POSICION_MOTOR_PA objPosicion in l_mae_posicion_motor)
                {
                    if (objMotor.ID_POSICION_MOTOR_PA == objPosicion.ID_POSICION_MOTOR_PA)
                    {
                        strTableBody.Append("<option value=" + objPosicion.ID_POSICION_MOTOR_PA + " selected='selected' >");
                        strTableBody.Append(objPosicion.DESCRIPCION_POSICION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objPosicion.ID_POSICION_MOTOR_PA + ">");
                        strTableBody.Append(objPosicion.DESCRIPCION_POSICION);
                        strTableBody.Append("</option>");
                    }
                    
                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='NUMERO_SERIE_MOTOR_" + cont + "' name='NUMERO_SERIE_MOTOR_" + cont + "' value='" + objMotor.NUMERO_SERIE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombofabmot sltchangefabricantemot_" + cont + "' id='XID_FABRICANTE_MOTOR_" + cont + "' name='XID_FABRICANTE_MOTOR_" + cont + "' onchange='cargarComboMotor(" + cont + ")'>");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");
                foreach (T_GENM_FABRICANTE_PA objFabricante in l_genm_fabricante)
                {
                    if (objMotor.XID_FABRICANTE_PA == objFabricante.XFABRICANTEPA)
                    {
                        strTableBody.Append("<option value=" + objFabricante.XFABRICANTEPA + " selected='selected' >");
                        strTableBody.Append(objFabricante.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objFabricante.XFABRICANTEPA + ">");
                        strTableBody.Append(objFabricante.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombomodmot sltchangemodelomot_" + cont + "' id='XID_MODELO_MOTOR_" + cont + "' name='XID_MODELO_MOTOR_" + cont + "' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");
                foreach (T_GENM_MODELO_PA objModelo in l_genm_modelo)
                {
                    if (objMotor.XID_MODELO_PA == objModelo.XMODELOPA)
                    {
                        strTableBody.Append("<option value=" + objModelo.XMODELOPA + " selected='selected' >");
                        strTableBody.Append(objModelo.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objModelo.XMODELOPA + ">");
                        strTableBody.Append(objModelo.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                
                    strTableBody.Append("<td>");
                    strTableBody.Append("<input type='text' class='form-control clshora' id='TSN_HORA_MOTOR_" + cont + "' name='TSN_HORA_MOTOR_" + cont + "' value='" + objMotor.TSN_HORA + "' />");
                    strTableBody.Append("</td>");

                    strTableBody.Append("<td>");
                    strTableBody.Append("<input type='text' class='form-control clsminuto' id='TSN_MINUTO_MOTOR_" + cont + "' name='TSN_MINUTO_MOTOR_" + cont + "' value='" + objMotor.TSN_MINUTO + "' />");
                    strTableBody.Append("</td>");

                    strTableBody.Append("<td>");
                    strTableBody.Append("<input type='text' class='form-control clsciclo' id='TSN_CICLO_MOTOR_" + cont + "' name='TSN_CICLO_MOTOR_" + cont + "' value='" + objMotor.TSN_CICLOS + "' />");
                    strTableBody.Append("</td>");

                    strTableBody.Append("<td>");
                    strTableBody.Append("<input type='text' class='form-control clshora' id='TSO_HORA_MOTOR_" + cont + "' name='TSO_HORA_MOTOR_" + cont + "' value='" + objMotor.TSO_HORA + "' />");
                    strTableBody.Append("</td>");

                    strTableBody.Append("<td>");
                    strTableBody.Append("<input type='text' class='form-control clsminuto' id='TSO_MINUTO_MOTOR_" + cont + "' name='TSO_MINUTO_MOTOR_" + cont + "' value='" + objMotor.TSO_MINUTO + "' />");
                    strTableBody.Append("</td>");

                    strTableBody.Append("<td>");
                    strTableBody.Append("<input type='text' class='form-control clsciclo' id='TSO_CICLO_MOTOR_" + cont + "' name='TSO_CICLO_MOTOR_" + cont + "' value='" + objMotor.TSO_CICLOS + "' />");
                    strTableBody.Append("</td>");

                    strTableBody.Append("<td>");
                    strTableBody.Append("<button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaMotor('" + cont + "') > <span class='glyphicon glyphicon-trash'></span></button>");
                    strTableBody.Append("</td>");
                
                
                
                strTableBody.Append("</tr>");
            }
            
            strTable.Append(strTableBody.ToString());
            strTable.Append("</table>");

            return strTable;
        }

        public StringBuilder prd_list_helice(List<T_GENM_HELICE_AERONAVE_IDS> l_t_genm_helice, List<T_GEND_POSICION_HELICES_PA> l_mae_posicion_helice, List<T_GENM_FABRICANTE_PA> l_genm_fabricante, List<T_GENM_MODELO_PA> l_genm_modelo)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            strTable.Append("<table class='table table-striped table-bordered table-hover table-condensed' id='tblHelice' >");

            strTable.Append("<tr>");

            strTable.Append("<th colspan='5' style='text-align: center;' >");
            strTable.Append("HELICE");
            strTable.Append("</th>");

            strTable.Append("<th colspan='3' style='text-align: center;' >");
            strTable.Append("TSN");
            strTable.Append("</th>");

            strTable.Append("<th colspan='3' style='text-align: center;' >");
            strTable.Append("TSO");
            strTable.Append("</th>");

            strTable.Append("<th rowspan='2' style='text-align: center;' >");
            strTable.Append("Acciones");
            strTable.Append("</th>");

            strTable.Append("</tr>");

            strTable.Append("<tr>");

            strTable.Append("<th style='text-align: center;display:none;' >");
            strTable.Append("XID_HELICE");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Item");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Posición");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Número Serie");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 200px;' >");
            strTable.Append("Fabricante");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 200px;' >");
            strTable.Append("Modelo");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Ciclo");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Ciclo");
            strTable.Append("</th>");


            strTable.Append("</tr>");


            int cont = 0;

            foreach (T_GENM_HELICE_AERONAVE_IDS objHelice in l_t_genm_helice)
            {
                cont = cont + 1;

                strTableBody.Append("<tr class='recorrerfila' id='filaHelice_" + cont + "' identificador='" + cont + "' >");

                strTableBody.Append("<td style='display:none;'>");
                strTableBody.Append("<input type='text' class='form-control'  id='XID_HELICE_AERONAVE_IDS_" + cont + "' name='XID_HELICE_AERONAVE_IDS_" + cont + "' value='" + objHelice.XID_HELICE_AERONAVE_IDS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td style='text-align: center;'>");
                strTableBody.Append(cont);
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micomboposheli sltchangeposheli_" + cont + "' id='ID_POSICION_HELICE_" + cont + "'  name='ID_POSICION_HELICE_" + cont + "' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");

                foreach (T_GEND_POSICION_HELICES_PA objPosicion in l_mae_posicion_helice)
                {
                    if (objHelice.ID_POSICION_HELICES_PA == objPosicion.ID_POSICION_HELICES_PA)
                    {
                        strTableBody.Append("<option value=" + objPosicion.ID_POSICION_HELICES_PA + " selected='selected' >");
                        strTableBody.Append(objPosicion.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objPosicion.ID_POSICION_HELICES_PA + ">");
                        strTableBody.Append(objPosicion.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='NUMERO_SERIE_HELICE_" + cont + "' name='NUMERO_SERIE_HELICE_" + cont + "' value='" + objHelice.NUMERO_SERIE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombofabheli sltchangefabricanteheli_" + cont + "'  id='XID_FABRICANTE_HELICE_" + cont + "'  name='XID_FABRICANTE_HELICE_" + cont + "' onchange='cargarComboHelice(" + cont + ")'>");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");
                foreach (T_GENM_FABRICANTE_PA objFabricante in l_genm_fabricante)
                {
                    if (objHelice.XID_FABRICANTE_PA == objFabricante.XFABRICANTEPA)
                    {
                        strTableBody.Append("<option value=" + objFabricante.XFABRICANTEPA + " selected='selected' >");
                        strTableBody.Append(objFabricante.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objFabricante.XFABRICANTEPA + ">");
                        strTableBody.Append(objFabricante.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombomodheli sltchangemodeloheli_" + cont + "' id='XID_MODELO_HELICE_" + cont + "' name='XID_MODELO_HELICE_" + cont + "' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");
                foreach (T_GENM_MODELO_PA objModelo in l_genm_modelo)
                {
                    if (objHelice.XID_MODELO_PA == objModelo.XMODELOPA)
                    {
                        strTableBody.Append("<option value=" + objModelo.XMODELOPA + " selected='selected' >");
                        strTableBody.Append(objModelo.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objModelo.XMODELOPA + ">");
                        strTableBody.Append(objModelo.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clshora' id='TSN_HORA_HELICE_" + cont + "' name='TSN_HORA_HELICE_" + cont + "' value='" + objHelice.TSN_HORA + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICE_" + cont + "' name='TSN_MINUTO_HELICE_" + cont + "' value='" + objHelice.TSN_MINUTO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICE_" + cont + "' name='TSN_CICLO_HELICE_" + cont + "' value='" + objHelice.TSN_CICLOS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clshora' id='TSO_HORA_HELICE_" + cont + "' name='TSO_HORA_HELICE_" + cont + "' value='" + objHelice.TSO_HORA + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICE_" + cont + "' name='TSO_MINUTO_HELICE_" + cont + "' value='" + objHelice.TSO_MINUTO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICE_" + cont + "' name='TSO_CICLO_HELICE_" + cont + "' value='" + objHelice.TSO_CICLOS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelice('" + cont + "') > <span class='glyphicon glyphicon-trash'></span></button>");
                strTableBody.Append("</td>");

                strTableBody.Append("</tr>");
            }

            strTable.Append(strTableBody.ToString());
            strTable.Append("</table>");

            return strTable;
        }

        public StringBuilder prd_list_helicoptero(List<T_GENM_HELICOPTERO_AERONAVE_IDS> l_t_genm_helicoptero, List<T_GEND_POSICION_HELICOPTERO_PA> l_mae_posicion_helicoptero, List<T_MAE_TIPO_HELICOPTERO_PA> l_T_Mae_Tipo_Helicoptero, List<T_GENM_FABRICANTE_PA> l_genm_fabricante, List<T_GENM_MODELO_PA> l_genm_modelo)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            strTable.Append("<table class='table table-striped table-bordered table-hover table-condensed' id='tblHelicoptero' >");

            strTable.Append("<tr>");

            strTable.Append("<th colspan='5' style='text-align: center;' >");
            strTable.Append("HELICOPTERO");
            strTable.Append("</th>");

            strTable.Append("<th colspan='3' style='text-align: center;' >");
            strTable.Append("TSN");
            strTable.Append("</th>");

            strTable.Append("<th colspan='3' style='text-align: center;' >");
            strTable.Append("TSO");
            strTable.Append("</th>");

            strTable.Append("<th rowspan='2' style='text-align: center;' >");
            strTable.Append("Acciones");
            strTable.Append("</th>");

            strTable.Append("</tr>");

            strTable.Append("<tr>");

            strTable.Append("<th style='text-align: center;display:none;' >");
            strTable.Append("XID_HELICOPTERO");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Item");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 250px;' >");
            strTable.Append("Posición");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Número Serie");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 200px;' >");
            strTable.Append("Fabricante");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 200px;' >");
            strTable.Append("Modelo");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Ciclo");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Ciclo");
            strTable.Append("</th>");


            strTable.Append("</tr>");


            int cont = 0;

            foreach (T_GENM_HELICOPTERO_AERONAVE_IDS objHelicoptero in l_t_genm_helicoptero)
            {
                cont = cont + 1;

                strTableBody.Append("<tr class='recorrerfila' id='filaHelicop_" + cont + "' identificador='" + cont + "' >");

                strTableBody.Append("<td style='display:none;'>");
                strTableBody.Append("<input type='text' class='form-control' id='XID_HELICOPTERO_AERONAVE_IDS_" + cont + "' name='XID_HELICOPTERO_AERONAVE_IDS_" + cont + "' value='" + objHelicoptero.XID_HELICOPTERO_AERONAVE_IDS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td style='text-align: center;'>");
                strTableBody.Append(cont);
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micomboposhelicop sltchangeposhelicop_" + cont + "' id='ID_POSICION_HELICOPTERO_" + cont + "' name='ID_POSICION_HELICOPTERO_" + cont + "'  >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");

                foreach (T_MAE_TIPO_HELICOPTERO_PA objTipoHelicoptero in l_T_Mae_Tipo_Helicoptero)
                {
                    if (objHelicoptero.ID_TIPO_HELICOPTERO_PA == objTipoHelicoptero.ID_TIPO_HELICOPTERO_PA)
                    {
                        strTableBody.Append("<option value=" + objTipoHelicoptero.ID_TIPO_HELICOPTERO_PA + " selected='selected' >");
                        strTableBody.Append(objTipoHelicoptero.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objTipoHelicoptero.ID_TIPO_HELICOPTERO_PA + ">");
                        strTableBody.Append(objTipoHelicoptero.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='NUMERO_SERIE_HELICOPTERO_" + cont + "' name='NUMERO_SERIE_HELICOPTERO_" + cont + "' value='" + objHelicoptero.NUMERO_SERIE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombofabhelicop sltchangefabricantehelicop_" + cont + "' id='XID_FABRICANTE_HELICOPTERO_" + cont + "' name='XID_FABRICANTE_HELICOPTERO_" + cont + "' onchange='cargarComboHelicoptero(" + cont + ")'>");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");
                foreach (T_GENM_FABRICANTE_PA objFabricante in l_genm_fabricante)
                {
                    if (objHelicoptero.XID_FABRICANTE_PA == objFabricante.XFABRICANTEPA)
                    {
                        strTableBody.Append("<option value=" + objFabricante.XFABRICANTEPA + " selected='selected' >");
                        strTableBody.Append(objFabricante.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objFabricante.XFABRICANTEPA + ">");
                        strTableBody.Append(objFabricante.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombomodhelicop sltchangemodelohelicop_" + cont + "' id='XID_MODELO_HELICOPTERO_" + cont + "' name='XID_MODELO_HELICOPTERO_" + cont + "'  >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");
                foreach (T_GENM_MODELO_PA objModelo in l_genm_modelo)
                {
                    if (objHelicoptero.XID_MODELO_PA == objModelo.XMODELOPA)
                    {
                        strTableBody.Append("<option value=" + objModelo.XMODELOPA + " selected='selected' >");
                        strTableBody.Append(objModelo.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objModelo.XMODELOPA + ">");
                        strTableBody.Append(objModelo.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clshora' id='TSN_HORA_HELICOPTERO_" + cont + "' name='TSN_HORA_HELICOPTERO_" + cont + "' value='" + objHelicoptero.TSN_HORA + "'  />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsminuto' id='TSN_MINUTO_HELICOPTERO_" + cont + "' name='TSN_MINUTO_HELICOPTERO_" + cont + "' value='" + objHelicoptero.TSN_MINUTO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsciclo' id='TSN_CICLO_HELICOPTERO_" + cont + "' name='TSN_CICLO_HELICOPTERO_" + cont + "' value='" + objHelicoptero.TSN_CICLOS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clshora' id='TSO_HORA_HELICOPTERO_" + cont + "' name='TSO_HORA_HELICOPTERO_" + cont + "' value='" + objHelicoptero.TSO_HORA + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsminuto' id='TSO_MINUTO_HELICOPTERO_" + cont + "' name='TSO_MINUTO_HELICOPTERO_" + cont + "' value='" + objHelicoptero.TSO_MINUTO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsciclo' id='TSO_CICLO_HELICOPTERO_" + cont + "' name='TSO_CICLO_HELICOPTERO_" + cont + "' value='" + objHelicoptero.TSO_CICLOS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaHelicoptero('" + cont + "') > <span class='glyphicon glyphicon-trash'></span></button>");
                strTableBody.Append("</td>");

                strTableBody.Append("</tr>");
            }

            strTable.Append(strTableBody.ToString());
            strTable.Append("</table>");

            return strTable;
        }

        public Dictionary<string, object> prd_inserta_aeronave_ids(T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_inserta_aeronave_ids(o_T_GENM_AERONAVE_IDS);
        }

        public StringBuilder prd_list_componente_falla(List<T_GENM_COMPONENTE_FALLA_IDS> l_t_genm_componente, List<T_MAE_COMPONENTE_PARTE_IDS> l_mae_componente_parte, List<T_MAE_CODIGO_ATA> l_mae_codigo_ata, List<T_MAE_SUB_CODIGO_ATA> l_mae_sub_codigo_ata)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            strTable.Append("<table class='table table-striped table-bordered table-hover table-condensed' id='tblComponente' >");

            strTable.Append("<tr>");

            strTable.Append("<th style='text-align: center;display:none;' >");
            strTable.Append("XID_COMPONENTE");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Item");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 150px;' >");
            strTable.Append("Código ATA");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 150px;' >");
            strTable.Append("Sub Código ATA");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Sistema");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Nombre");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Fabricante");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Modelo");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Número Serie");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Número Parte");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("TSN Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("TSN Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("TSO Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("TSO Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 150px;' >");
            strTable.Append("Estado");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Acciones");
            strTable.Append("</th>");


            strTable.Append("</tr>");


            int cont = 0;

            foreach (T_GENM_COMPONENTE_FALLA_IDS objComponenteFalla in l_t_genm_componente)
            {
                cont = cont + 1;

                strTableBody.Append("<tr class='recorrerfila' id='filaComponente_" + cont + "' identificador='" + cont + "' >");

                strTableBody.Append("<td style='display:none;'>");
                strTableBody.Append("<input type='text' class='form-control'  id='XID_COMPONENTE_FALLA_IDS_" + cont + "' name='XID_COMPONENTE_FALLA_IDS_" + cont + "' value='" + objComponenteFalla.XID_COMPONENTE_FALLA_IDS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td style='text-align: center;'>");
                strTableBody.Append(cont);
                strTableBody.Append("</td>");
                /*
                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='CODIGO_ATA_" + cont + "' name='CODIGO_ATA_" + cont + "' value='" + objComponenteFalla.CODIGO_ATA + "' />");
                strTableBody.Append("</td>");
                */

                strTableBody.Append("<td>");                
                strTableBody.Append("<select class='form-control micombocodigoata' id='XID_CODIGO_ATA_" + cont + "'  name='XID_CODIGO_ATA_" + cont + "' onchange='cargarComboSubCodAta(" + cont + ")' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");

                foreach (T_MAE_CODIGO_ATA objCodigoAta in l_mae_codigo_ata)
                {
                    if (objComponenteFalla.XID_CODIGO_ATA == objCodigoAta.XID_CODIGO_ATA)
                    {
                        strTableBody.Append("<option value=" + objCodigoAta.XID_CODIGO_ATA + " selected='selected' >");
                        strTableBody.Append(objCodigoAta.CODIGO);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objCodigoAta.XID_CODIGO_ATA + ">");
                        strTableBody.Append(objCodigoAta.CODIGO);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");


                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombosubcodigoata' id='XID_SUB_CODIGO_ATA_" + cont + "'  name='XID_SUB_CODIGO_ATA_" + cont + "' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");

                foreach (T_MAE_SUB_CODIGO_ATA objSubCodigoAta in l_mae_sub_codigo_ata)
                {
                    if (objComponenteFalla.XID_SUB_CODIGO_ATA == objSubCodigoAta.XID_SUB_CODIGO_ATA)
                    {
                        strTableBody.Append("<option value=" + objSubCodigoAta.XID_SUB_CODIGO_ATA + " selected='selected' >");
                        strTableBody.Append(objSubCodigoAta.SUB_CODIGO);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objSubCodigoAta.XID_SUB_CODIGO_ATA + ">");
                        strTableBody.Append(objSubCodigoAta.SUB_CODIGO);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");


                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='SISTEMA_" + cont + "' name='SISTEMA_" + cont + "' value='" + objComponenteFalla.SISTEMA + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='NOMBRE_" + cont + "' name='NOMBRE_" + cont + "' value='" + objComponenteFalla.NOMBRE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='FABRICANTE_" + cont + "' name='FABRICANTE_" + cont + "' value='" + objComponenteFalla.FABRICANTE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='MODELO_" + cont + "' name='MODELO_" + cont + "' value='" + objComponenteFalla.MODELO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='NUMERO_SERIE_" + cont + "' name='NUMERO_SERIE_" + cont + "' value='" + objComponenteFalla.NUMERO_SERIE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='NUMERO_PARTE_" + cont + "' name='NUMERO_PARTE_" + cont + "' value='" + objComponenteFalla.NUMERO_PARTE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clshora' id='TSN_HORA_" + cont + "' name='TSN_HORA_" + cont + "' value='" + objComponenteFalla.TSN_HORA + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsminuto' id='TSN_MINUTO_" + cont + "' name='TSN_MINUTO_" + cont + "' value='" + objComponenteFalla.TSN_MINUTO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clshora' id='TSO_HORA_" + cont + "' name='TSO_HORA_" + cont + "' value='" + objComponenteFalla.TSO_HORA + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsminuto' id='TSO_MINUTO_" + cont + "' name='TSO_MINUTO_" + cont + "' value='" + objComponenteFalla.TSO_MINUTO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombocomponente' id='XID_COMPONENTE_PARTE_IDS_" + cont + "'  name='XID_COMPONENTE_PARTE_IDS_" + cont + "' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");

                foreach (T_MAE_COMPONENTE_PARTE_IDS objParte in l_mae_componente_parte)
                {
                    if (objComponenteFalla.XID_COMPONENTE_PARTE_IDS == objParte.XID_COMPONENTE_PARTE_IDS)
                    {
                        strTableBody.Append("<option value=" + objParte.XID_COMPONENTE_PARTE_IDS + " selected='selected' >");
                        strTableBody.Append(objParte.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objParte.XID_COMPONENTE_PARTE_IDS + ">");
                        strTableBody.Append(objParte.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");
                
                strTableBody.Append("<td>");
                strTableBody.Append("<button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaComponente('" + cont + "') > <span class='glyphicon glyphicon-trash'></span></button>");
                strTableBody.Append("</td>");

                strTableBody.Append("</tr>");
            }

            strTable.Append(strTableBody.ToString());
            strTable.Append("</table>");

            return strTable;
        }

        public StringBuilder prd_list_componente_correctiva(List<T_GENM_COMPO_CORRECTIVA_IDS> l_t_genm_comp_correctiva, List<T_MAE_COMPONENTE_PARTE_IDS> l_mae_componente_parte)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            strTable.Append("<table class='table table-striped table-bordered table-hover table-condensed' id='tblComponenteCorrectiva' >");

            strTable.Append("<tr>");

            strTable.Append("<th style='text-align: center;display:none;' >");
            strTable.Append("XID_COMPONENTE_CORRECTIVA");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Item");
            strTable.Append("</th>");
            
            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Nombre");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Fabricante");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Modelo");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Número Serie");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Número Parte");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("TSN Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("TSN Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("TSO Hora");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("TSO Minuto");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;min-width: 150px;' >");
            strTable.Append("Estado");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Acciones");
            strTable.Append("</th>");


            strTable.Append("</tr>");


            int cont = 0;

            foreach (T_GENM_COMPO_CORRECTIVA_IDS objCompCorrectiva in l_t_genm_comp_correctiva)
            {
                cont = cont + 1;

                strTableBody.Append("<tr class='recorrerfila' id='filaComponenteCorrectiva_" + cont + "' identificador='" + cont + "' >");

                strTableBody.Append("<td style='display:none;'>");
                strTableBody.Append("<input type='text' class='form-control'  id='CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + cont + "' name='CORRECTIVA_XID_COMPONENTE_CORRECTIVA_IDS_" + cont + "' value='" + objCompCorrectiva.XID_COMPO_CORRECTIVA_IDS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td style='text-align: center;'>");
                strTableBody.Append(cont);
                strTableBody.Append("</td>");
                
                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='CORRECTIVA_NOMBRE_" + cont + "' name='CORRECTIVA_NOMBRE_" + cont + "' value='" + objCompCorrectiva.NOMBRE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='CORRECTIVA_FABRICANTE_" + cont + "' name='CORRECTIVA_FABRICANTE_" + cont + "' value='" + objCompCorrectiva.FABRICANTE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='CORRECTIVA_MODELO_" + cont + "' name='CORRECTIVA_MODELO_" + cont + "' value='" + objCompCorrectiva.MODELO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='CORRECTIVA_NUMERO_SERIE_" + cont + "' name='CORRECTIVA_NUMERO_SERIE_" + cont + "' value='" + objCompCorrectiva.NUMERO_SERIE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control' id='CORRECTIVA_NUMERO_PARTE_" + cont + "' name='CORRECTIVA_NUMERO_PARTE_" + cont + "' value='" + objCompCorrectiva.NUMERO_PARTE + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clshora' id='CORRECTIVA_TSN_HORA_" + cont + "' name='CORRECTIVA_TSN_HORA_" + cont + "' value='" + objCompCorrectiva.TSN_HORA + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsminuto' id='CORRECTIVA_TSN_MINUTO_" + cont + "' name='CORRECTIVA_TSN_MINUTO_" + cont + "' value='" + objCompCorrectiva.TSN_MINUTO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clshora' id='CORRECTIVA_TSO_HORA_" + cont + "' name='CORRECTIVA_TSO_HORA_" + cont + "' value='" + objCompCorrectiva.TSO_HORA + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<input type='text' class='form-control clsminuto' id='CORRECTIVA_TSO_MINUTO_" + cont + "' name='CORRECTIVA_TSO_MINUTO_" + cont + "' value='" + objCompCorrectiva.TSO_MINUTO + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombocomponentecorrec' id='CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + cont + "'  name='CORRECTIVA_XID_COMPONENTE_PARTE_IDS_" + cont + "' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");

                foreach (T_MAE_COMPONENTE_PARTE_IDS objParte in l_mae_componente_parte)
                {
                    if (objCompCorrectiva.XID_COMPONENTE_PARTE_IDS == objParte.XID_COMPONENTE_PARTE_IDS)
                    {
                        strTableBody.Append("<option value=" + objParte.XID_COMPONENTE_PARTE_IDS + " selected='selected' >");
                        strTableBody.Append(objParte.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objParte.XID_COMPONENTE_PARTE_IDS + ">");
                        strTableBody.Append(objParte.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }
                strTableBody.Append("</select>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfilaComponenteCorrectiva('" + cont + "') > <span class='glyphicon glyphicon-trash'></span></button>");
                strTableBody.Append("</td>");

                strTableBody.Append("</tr>");
            }

            strTable.Append(strTableBody.ToString());
            strTable.Append("</table>");

            return strTable;
        }

        public StringBuilder prd_list_condicion(List<T_GENM_CONDICION_AERONAVE_IDS> l_t_genm_condicion_aer_ids, List<T_MAE_SITUACION_IDS> l_mae_situacion)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            strTable.Append("<table class='table table-striped table-bordered table-hover table-condensed' id='tblDefecto' >");

            strTable.Append("<tr>");

            strTable.Append("<th style='text-align: center;display:none;' >");
            strTable.Append("XID_CONDICION_AERONAVE");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;display:none;' >");
            strTable.Append("XID_CONDICION");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Item");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Descripcion");
            strTable.Append("</th>");

            strTable.Append("<th style='text-align: center;' >");
            strTable.Append("Estado");
            strTable.Append("</th>");
            

            strTable.Append("</tr>");


            int cont = 0;

            foreach (T_GENM_CONDICION_AERONAVE_IDS objCondicionAer in l_t_genm_condicion_aer_ids)
            {
                cont = cont + 1;

                strTableBody.Append("<tr class='recorrerfila' identificador='" + cont + "' >");

                strTableBody.Append("<td style='display:none;'>");
                strTableBody.Append("<input type='text' class='form-control'  id='XID_CONDICION_AERONAVE_IDS_" + cont + "' name='XID_CONDICION_AERONAVE_IDS_" + cont + "' value='" + objCondicionAer.XID_CONDICION_AERONAVE_IDS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td style='display:none;'>");
                strTableBody.Append("<input type='text' class='form-control' id='XID_CONDICION_IDS_" + cont + "' name='XID_CONDICION_IDS_" + cont + "' value='" + objCondicionAer.XID_CONDICION_IDS + "' />");
                strTableBody.Append("</td>");

                strTableBody.Append("<td style='text-align: center;'>");
                strTableBody.Append(cont);
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append(objCondicionAer.DESCRIPCION);
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<select class='form-control micombosituacion' id='XID_SITUACION_IDS_" + cont + "'  name='XID_SITUACION_IDS_" + cont + "' >");
                strTableBody.Append("<option value='0'>[SELECCIONE]</option>");

                foreach (T_MAE_SITUACION_IDS objSituacion in l_mae_situacion)
                {
                    if (objCondicionAer.XID_SITUACION_IDS == objSituacion.XID_SITUACION_IDS)
                    {
                        strTableBody.Append("<option value=" + objSituacion.XID_SITUACION_IDS + " selected='selected' >");
                        strTableBody.Append(objSituacion.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }
                    else
                    {
                        strTableBody.Append("<option value=" + objSituacion.XID_SITUACION_IDS + ">");
                        strTableBody.Append(objSituacion.DESCRIPCION);
                        strTableBody.Append("</option>");
                    }

                }

                strTableBody.Append("</select>");
                strTableBody.Append("</td>");


                strTableBody.Append("</tr>");
            }

            strTable.Append(strTableBody.ToString());
            strTable.Append("</table>");

            return strTable;
        }

        public Dictionary<string, object> prd_update_aeronave_ids(T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_update_aeronave_ids(o_T_GENM_AERONAVE_IDS);        
        }

        public List<T_GENM_AERONAVE_IDS> prd_pagina_aeronave_IDS(string objPersonaJuridica, string objMatricula, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_pagina_aeronave_IDS(objPersonaJuridica, objMatricula, NumPag, CantRegxPag);
        }

        public List<T_GENM_AERONAVE_IDS> prd_lista_matricula_ids(string Index)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_lista_matricula_ids(Index);
        }

        public List<T_GENM_AERONAVE_IDS> prd_pagina_det_aeronave_IDS(string objMatricula)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_pagina_det_aeronave_IDS(objMatricula);
        }

        public T_GENM_AERONAVE_IDS prd_select_aeronave_ids(T_GENM_AERONAVE_IDS o_T_Genm_Aeronave_IDS)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_select_aeronave_ids(o_T_Genm_Aeronave_IDS);
        }

        public Dictionary<string, object> prd_inserta_archivo_aero_ids(T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_inserta_archivo_aero_ids(o_T_GENM_AERONAVE_IDS);
        }

        public Dictionary<string, object> prd_update_expediente_ids(T_GENM_AERONAVE_IDS o_T_Gend_Archivo_IDS)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_update_expediente_ids(o_T_Gend_Archivo_IDS);
        }

        public T_GENM_AERONAVE_IDS prd_get_expediente_ids(string Index)
        {
            return new T_GENM_AERONAVE_IDS_DA().prd_get_expediente_ids(Index);
        }

    }
}

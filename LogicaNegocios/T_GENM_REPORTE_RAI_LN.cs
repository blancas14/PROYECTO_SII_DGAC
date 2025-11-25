using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_REPORTE_RAI_LN
    {
        public Dictionary<string, object> prd_inserta_Reporte_Rai(T_GENM_REPORTE_RAI o_TGENM_REPORTE_RAI)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_inserta_Reporte_Rai(o_TGENM_REPORTE_RAI);
        }
        public List<T_GENM_REPORTE_RAI> prd_pagina_reporte_rai(int page, int pageSize)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_pagina_reporte_rai(page, pageSize);
        }
        public T_GENM_REPORTE_RAI prd_det_Reporte_Rai(T_GENM_REPORTE_RAI o_TGENM_REPORTE_RAI)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_det_Reporte_Rai(o_TGENM_REPORTE_RAI);
        }
        public Dictionary<string, object> prd_inserta_Reporte_Rai_Destinatario(T_GEND_REPORTE_RAI_DESTI o_TGENM_REPORTE_RAI)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_inserta_Reporte_Rai_Destinatario(o_TGENM_REPORTE_RAI);
        }
        public List<T_GEND_REPORTE_RAI_DESTI> prd_pagina_reporte_rai_Destinatario(int page, int pageSize, int ID_REPORTE_RAI)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_pagina_reporte_rai_Destinatario(page, pageSize, ID_REPORTE_RAI);
        }
        /*
        public List<T_GEND_REPORTE_RAI_AERONAVE_PA> prd_pagina_Matriculas_Asignadas(int page, int pageSize, string XId_Reporte_Rai)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_pagina_Matriculas_Asignadas(page, pageSize, XId_Reporte_Rai);
        }
        public Dictionary<string, object> prd_Asigna_Matricula(T_GEND_REPORTE_RAI_AERONAVE_PA obj_GEND_REPORTE_RAI_AERONAVE_PA)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_Asigna_Matricula(obj_GEND_REPORTE_RAI_AERONAVE_PA);
        }
        public Dictionary<string, object> prd_Remove_Matricula(T_GEND_REPORTE_RAI_AERONAVE_PA obj_GEND_REPORTE_RAI_AERONAVE_PA)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_Remove_Matricula(obj_GEND_REPORTE_RAI_AERONAVE_PA);
        }
        */
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_pagina_Inspectores(string objPersonaJuridica)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_pagina_Inspectores(objPersonaJuridica);
        }

        public List<BEAutocomplete> prd_BuscaMatriculaRAI(string Filtro)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_BuscaMatriculaRAI(Filtro);
        }


        public StringBuilder rpt_ConsultaInformacionEmpresa(string XPERSONA_JURIDICA)
        {

            StringBuilder strTableHeaderPV = new StringBuilder();
            StringBuilder strTableBodyPV = new StringBuilder();
            StringBuilder strTableHeadContacto = new StringBuilder();
            StringBuilder strTablePA = new StringBuilder();
            StringBuilder strTableBodyContacto = new StringBuilder();

            StringBuilder strTableGeneral = new StringBuilder();

            List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_REPORTE_RAI_LN().prd_pagina_Inspectores(XPERSONA_JURIDICA);

            int cant_inspectores = 0;
            int cant_contacto = 0;
            string Value_Inspector = "";

            int cont = 0;

            cant_inspectores = l_GENM_TIPO_INSPECTOR_EMP_DS.Count();


            //Inicio div 2
            strTableGeneral.Append("<div class='col-md-12'>");

            strTableGeneral.Append("<fieldset class='dhhBorder'>");
            strTableGeneral.Append("<legend class='dhhBorder'><strong>Plan de Vigilancia</strong></legend>");
            strTableGeneral.Append("<div class='col-md-12' align='center' style=' overflow: auto; '>");
            strTableGeneral.Append("<div class='form-group'>");
            //Inicio Contenido div 2



            strTableHeaderPV.Append("<table border='1'  id='grid_Inspectores' class='tableContent'> ");
            strTableHeaderPV.Append("<thead>");
            strTableHeaderPV.Append("<tr style='background-color: #D8D8D8;'>");
            strTableHeaderPV.Append("<th colspan='5' class='text-center'><b>.:: LISTADO DE INSPECTORES RESPONSABLES ::.</b></th>");
            strTableHeaderPV.Append("</tr>");
            strTableHeaderPV.Append("</thead>");

            strTableHeaderPV.Append("<tr style='background-color: #D8D8D8;'>");
            strTableHeaderPV.Append("<td class='text-center'><a class='offsite' ><input style='height:15px; width:15px;' type='checkbox'  id='ChbxInspectorAll' /></a></td>");
            strTableHeaderPV.Append("<td class='text-center'><strong>GIRO</strong></td>");
            strTableHeaderPV.Append("<td class='text-center'><strong>HABILITACIÓN</strong></td>");
            strTableHeaderPV.Append("<td class='text-center'><strong>INSPECTOR</strong></td>");
            strTableHeaderPV.Append("<td class='text-center'><strong>CARGO</strong></td>");
            strTableHeaderPV.Append("</tr>");

            if (cant_inspectores > 0)
            {
                strTableBodyPV.Append("<tbody>");

                foreach (T_GENM_TIPO_INSPECTOR_EMP_DS Obj_INSPECTOR_EMP_DS in l_GENM_TIPO_INSPECTOR_EMP_DS)
                {
                    Value_Inspector = Obj_INSPECTOR_EMP_DS.ID_GIRO.ToString() + "|" +
                                    Obj_INSPECTOR_EMP_DS.ID_HABILITACION + "|" +
                                    Obj_INSPECTOR_EMP_DS.ID_PERSONA_JURIDICA + "|" +
                                    Obj_INSPECTOR_EMP_DS.XINSPECTOR + "|" +
                                    Obj_INSPECTOR_EMP_DS.XID_TIPO_INSPECTOR;

                    strTableBodyPV.Append("<tr class='tr_hover'>");
                    strTableBodyPV.Append("<td class='text-center'> <input style='height:15px; width:15px;'  type='checkbox' name='chkInspector[]' id='chkInspector[]'  value=" + Value_Inspector + " /></td>");
                    strTableBodyPV.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XID_GIRO.ToString() + "</td>");
                    strTableBodyPV.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XID_HABILITACION.ToString() + "</td>");
                    strTableBodyPV.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XNOMBREINSPECTOR.ToString() + "</td>");
                    strTableBodyPV.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XTIPOINSPECTOR.ToString() + "</td>");
                    strTableBodyPV.Append("</tr>");
                }

                strTableBodyPV.Append("</tbody>");
            }
            else
            {
                strTableBodyPV.Append("<tbody>");
                strTableBodyPV.Append("<tr>");
                strTableBodyPV.Append("<td colspan=5 class='text-center' width='100%'><font color='red' ><label class='control-label'>NO EXISTEN INSPECTORES VIGENTES</label></font></td>");
                strTableBodyPV.Append("</tr>");
                strTableBodyPV.Append("</tbody>");
            }

            strTableHeaderPV.Append(strTableBodyPV.ToString());
            strTableHeaderPV.Append("</table>");

            strTableGeneral.Append(strTableHeaderPV.ToString());

            //Fin Contenido div 2
            strTableGeneral.Append("</div>");
            strTableGeneral.Append("</div>");
            strTableGeneral.Append("</fieldset>");

            strTableGeneral.Append("</div>");
            //Fin div 2


            List<T_GENM_CONTACTO> l_GENM_CONTACTO = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(XPERSONA_JURIDICA, "", "", 1, 999);
            cant_contacto = l_GENM_CONTACTO.Count();

            strTableGeneral.Append("<h4><u>Contactos:</u></h4>");

            strTableGeneral.Append("<div class='col-md-12' style='padding-bottom:15px;'>");
            strTableGeneral.Append("<div align='center' style='height: 300px; overflow: auto; '>");

            strTableHeadContacto.Append("<table border='1'  id='grid_Inspectores' class='tableContent'>");

            strTableHeadContacto.Append("<tr style='background-color: #D8D8D8;'>");
            strTableHeadContacto.Append("<td width='20px;' style='width=20px;' class='text-center'>N°</td>");
            strTableHeadContacto.Append("<td class='text-center'>NOMBRE</td>");
            strTableHeadContacto.Append("<td class='text-center'>CARGO</td>");
            strTableHeadContacto.Append("<td class='text-center'>DIRECCION</td>");
            strTableHeadContacto.Append("<td class='text-center'>CORREO</td>");
            strTableHeadContacto.Append("<td class='text-center'>TELEFONOS </td>");
            strTableHeadContacto.Append("</tr>");

            strTableGeneral.Append(strTableHeadContacto.ToString());

            if (cant_contacto > 0)
            {
                cont = 0;
                strTableBodyContacto.Append("<tbody>");
                foreach (T_GENM_CONTACTO Obj_T_GENM_CONTACTO in l_GENM_CONTACTO)
                {
                    cont++;
                    strTableBodyContacto.Append("<tr class='tr_hover'>");
                    strTableBodyContacto.Append("<td width='20px;' style='width=20px;' class='text-center'>" + cont.ToString() + "</td>");
                    strTableBodyContacto.Append("<td width='300px;' style='width=300px;' class='text-left'>" + Obj_T_GENM_CONTACTO.APELLIDOS.ToString().Trim() + ", " + Obj_T_GENM_CONTACTO.NOMBRES.ToString().Trim() + "</td>");
                    strTableBodyContacto.Append("<td width='300px;' style='width=300px;' class='text-left'>" + Obj_T_GENM_CONTACTO.CARGO_DESCRIPCION.ToString() + "</td>");
                    strTableBodyContacto.Append("<td width='350px;' style='width=350px;' class='text-left'>" + Obj_T_GENM_CONTACTO.DIRECCION.ToString() + "</td>");
                    strTableBodyContacto.Append("<td width='250px;' style='width=250px;' class='text-left'>" + Obj_T_GENM_CONTACTO.CORREO.ToString() + "</td>");
                    strTableBodyContacto.Append("<td width='150px;' style='width=150px;' class='text-left'>" + Obj_T_GENM_CONTACTO.TELEFONO.ToString().Trim() + " / " + Obj_T_GENM_CONTACTO.TELEFONO_ADICIONAL.ToString().Trim() + "</td>");
                    strTableBodyContacto.Append("</tr>");
                }
                strTableBodyContacto.Append("</tbody>");
            }
            else
            {
                strTableBodyContacto.Append("<tbody>");
                strTableBodyContacto.Append("<tr>");
                strTableBodyContacto.Append("<td colspan=6 class='text-center' width='100%'><font color='red' ><label class='control-label'>NO HAY CONTACTOS REGISTRADOS</label></font></td>");
                strTableBodyContacto.Append("</tr>");
                strTableBodyContacto.Append("</tbody>");

            }


            strTableBodyContacto.Append("</table>");

            strTableGeneral.Append(strTableBodyContacto.ToString());

            strTableGeneral.Append("</div>");
            strTableGeneral.Append("</div>");




            return strTableGeneral;
        }


        public T_GENM_REPORTE_RAI prd_detail_Reporte_Rai(T_GENM_REPORTE_RAI o_TGENM_REPORTE_RAI)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_detail_Reporte_Rai(o_TGENM_REPORTE_RAI);
        }

        public StringBuilder rpt_ConsultaNotificaciones(string In_Id_Usuario)
        {
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTable = new StringBuilder();

            List<BENotificacion> l_BENotificacion = new T_GENM_REPORTE_RAI_DA().prd_pagina_Notificacion(In_Id_Usuario);

            string Total_Virtual = "";
            string _ruta = "";

            if (l_BENotificacion.Count() > 0)
            {
                foreach (BENotificacion Obj_BENotificacion in l_BENotificacion)
                {
                    _ruta = Obj_BENotificacion.RUTA.ToString().Trim() + "?XID_TIPO_NOTIFICACION=" + Obj_BENotificacion.XID_NOTIFICACION.ToString().Trim();

                    strTableBody.Append("<li>");
                    strTableBody.Append("<a href='" + _ruta.ToString() + "'><span class='badge'>" + Obj_BENotificacion.CANTIDAD + "</span>&nbsp;&nbsp;<i class='fa fa-podcast' aria-hidden='true'></i>" + Obj_BENotificacion.STR_NOMBRE.ToString().Trim() + " </a>");
                    strTableBody.Append("</li>");

                    Total_Virtual = Obj_BENotificacion.TOTAL_VIRTUAL.ToString().Trim();
                }
            }
            else
            {
                strTableBody.Append("<li>");
                strTableBody.Append("<a href='#'>Sin Notificaciones</a>");
                strTableBody.Append("</li>");
            }

            strTable.Append(strTableBody.ToString());
            strTable.Append("||" + Total_Virtual.ToString().Trim() + "||true");

            return strTable;
        }

        public Dictionary<string, object> prd_Recepciona_Rai(T_GENM_NOTIFICACION_SIIDGAC obj_Notificacion)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_Recepciona_Rai(obj_Notificacion);
        }

        public List<T_GENM_REPORTE_RAI> sp_pagina_traslado_rai(int Id_CT, int page, int pageSize)
        {
            return new T_GENM_REPORTE_RAI_DA().sp_pagina_traslado_rai(Id_CT, page, pageSize);
        }

        public T_GENM_REPORTE_RAI prd_get_reporte_rai(int Id_Reporte_Rai)
        {
            return new T_GENM_REPORTE_RAI_DA().prd_get_reporte_rai(Id_Reporte_Rai);
        }


    }
}

using AccesoDatos;
using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_USUARIO_LN
    {
        public T_GENM_USUARIO prd_logym(T_GENM_USUARIO o_GENM_USUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_logym(o_GENM_USUARIO);
        }

        public List<T_GENM_USUARIO> prd_get_usuarios(string LOGIN, int ID_PERFIL)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuarios(LOGIN, ID_PERFIL);
        }

        public List<T_GENM_PERFIL> prd_get_perfiles()
        {
            return new T_GENM_USUARIO_DA().prd_get_perfiles();
        }

        public T_GENM_USUARIO prd_get_usuario(int ID_USUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuario(ID_USUARIO);
        }

        public Dictionary<string, object> prd_create_usuario(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_create_usuario(o_Usuario);
        }

        public List<T_GENM_PERSONA_NATURAL> prd_get_personas(string NOMBRE_COMPLETO, bool FLAG_USUARIO_INTERNO)
        {
            return new T_GENM_USUARIO_DA().prd_get_personas(NOMBRE_COMPLETO, FLAG_USUARIO_INTERNO);
        }

        public Dictionary<string, object> prd_update_usuario(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_update_usuario(o_Usuario);
        }
        public Dictionary<string, object> prd_inserta_usuario_perfil(T_GEND_USUARIO_PERFIL o_TGEND_USUARIO_PERFIL)
        {
            return new T_GENM_USUARIO_DA().prd_inserta_usuario_perfil(o_TGEND_USUARIO_PERFIL);
        }
        public Dictionary<string, object> prd_delete_usu_perfil_estado(T_GENM_USUARIO o_TGEM_USUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_delete_usu_perfil_estado(o_TGEM_USUARIO);
        }
        public string prd_select_gend_usuario_perfil(string Id_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_select_gend_usuario_perfil(Id_Usuario);
        }
        public Dictionary<string, object> prd_inserta_usuario_general(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_inserta_usuario_general(o_Usuario);
        }
        public T_GENM_USUARIO prd_get_usuario_general(string XID_USUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuario_general(XID_USUARIO);
        }
        public List<string> prd_select_usuario_perfil(string XUSUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_select_usuario_perfil(XUSUARIO);
        }
        public List<string> prd_select_giro_perfil(string XUSUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_select_giro_perfil(XUSUARIO);
        }

        /*EXTRANET*/
        public List<T_GENM_PERFIL> prd_get_perfilesE(string xid_personajuriudica)
        {
            return new T_GENM_USUARIO_DA().prd_get_perfilesE(xid_personajuriudica);
        }

        public List<T_GENM_USUARIO> prd_get_usuariosE(string xid_persona_juridica, int id_usuario, string LOGIN, int ID_PERFIL)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuariosE(xid_persona_juridica,id_usuario, LOGIN, ID_PERFIL);
        }

        public List<T_GENM_PERSONA_NATURAL> prd_get_personasE(string NOMBRE_COMPLETO, int ID_PERSONA_NATURAL, string XIDPERSONA_JURIDICA)
        {
            return new T_GENM_USUARIO_DA().prd_get_personasE(NOMBRE_COMPLETO, ID_PERSONA_NATURAL, XIDPERSONA_JURIDICA);
        }
        public List<string> prd_get_usuario_Giro(string xid_usuario)
        {
            List<T_GEND_USUARIO_GIRO> l_Usuario_Giro = new T_GEND_USUARIO_GIRO_DA().prd_get_usuario_Giro(xid_usuario);
            List<string> l_string = new  List<string>();
            if (l_Usuario_Giro!=null)
            { 
                foreach (T_GEND_USUARIO_GIRO item in l_Usuario_Giro)
	            {
                    l_string.Add(item.XID_GIRO);
	            }
                

            }
            return l_string;
        }

        public Dictionary<string, object> prd_delete_usu_giro_estado(T_GENM_USUARIO o_TGEM_USUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_delete_usu_giro_estado(o_TGEM_USUARIO);
        }

        public List<T_GENM_USUARIO> prd_get_usuariosPJ(string LOGIN, string XPERSONAJURIDICA)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuariosPJ(LOGIN, XPERSONAJURIDICA);
        }

        public Dictionary<string, object> prd_update_usuarioPJ(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_update_usuarioPJ(o_Usuario);
        }
        public Dictionary<string, object> prd_inserta_usuario_generalPJ(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_inserta_usuario_generalPJ(o_Usuario);
        }

        public List<T_GENM_USUARIO> prd_get_GrupousuariosPJ(string LOGIN)
        {
            return new T_GENM_USUARIO_DA().prd_get_GrupousuariosPJ(LOGIN);
        }

        public List<T_GENM_USUARIO> prd_pagina_RecoverLogin(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_pagina_RecoverLogin(o_Usuario);
        }

        public List<T_GENM_USUARIO> prd_get_usuario_pj(string Id_Persona_Juridica)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuario_pj(Id_Persona_Juridica);
        }

        public List<T_GENM_USUARIO> prd_pagina_usuario_ex(string LOGIN, string Id_Persona_Juridica)
        {
            return new T_GENM_USUARIO_DA().prd_pagina_usuario_ex(LOGIN, Id_Persona_Juridica);
        }

        public List<T_GENM_PERSONA_NATURAL> prd_pagina_personas_ex(string NOMBRE_COMPLETO)
        {
            return new T_GENM_USUARIO_DA().prd_pagina_personas_ex(NOMBRE_COMPLETO);
        }

        public Dictionary<string, object> prd_inserta_user_general(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_inserta_user_general(o_Usuario);
        }

        public Dictionary<string, object> prd_update_usuario_fecha(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_update_usuario_fecha(o_Usuario);
        }

        public List<T_GENM_USUARIO> prd_get_user_avsec_pj(string Id_Persona_Juridica)
        {
            return new T_GENM_USUARIO_DA().prd_get_user_avsec_pj(Id_Persona_Juridica);
        }
        public List<T_GENM_USUARIO> prd_mail_inspector_dsa(int Id_Inspector, int Id_Coordinacion_Tecnica)
        {
            return new T_GENM_USUARIO_DA().prd_mail_inspector_dsa(Id_Inspector, Id_Coordinacion_Tecnica);
        }
        public Dictionary<string, object> prd_inserta_usuario_ide(BERegistrarUsuarioIDE o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_inserta_usuario_ide(o_Usuario);
        }
        public List<T_GENM_USUARIO> prd_get_filtros(string fec_inicio, string fec_fin, bool In_Flg)
        {
            return new T_GENM_USUARIO_DA().prd_get_filtros(fec_inicio, fec_fin, In_Flg);
        }
        public List<T_GENM_USUARIO> prd_user_avsec(string Id_Persona_Juridica, int Id_Perfil)
        {
            return new T_GENM_USUARIO_DA().prd_user_avsec(Id_Persona_Juridica, Id_Perfil);
        }

        public StringBuilder rptUsuarioAvsec(string Id_Persona_Juridica, string Id_Usuario, int Id_Perfil, int Id_Tipo_Reporte)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableGroupExtranjero = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();

            string idx = "";

            List<T_GENM_USUARIO> l_Usuario_Avsec = new T_GENM_USUARIO_DA().prd_rpt_logeos_avsec(Id_Persona_Juridica, Id_Usuario, Id_Perfil, Id_Tipo_Reporte);

            strBodyBegin.Append("<div class='col-md-12' align='center' style='overflow: auto;'>");
            strBodyBegin.Append("<div class='form-group'>");
            strBodyBegin.Append("<div align='center'>");
            strBodyBegin.Append("<b style='font-size: 16pt'>Listado de Usuarios Logeados</b>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("<table border='1' id='grid_Usuarios' class='tableContent'>");

            strBodyBegin.Append("<tr style='background-color: #D8D8D8;'>");
            //strBodyBegin.Append("<th class='text-center'><a class='offsite' ><input style='height:15px; width:15px;'  type='checkbox'  id='ChbxUsuarioAll' /> </a></td>");
            strBodyBegin.Append("<th class='text-center'> N° </td>");            
            strBodyBegin.Append("<th class='text-center'> EMPRESA </td>");
            strBodyBegin.Append("<th class='text-center'> PERSONA </td>");
            strBodyBegin.Append("<th class='text-center'> USUARIO </td>");
            strBodyBegin.Append("<th class='text-center'> ULTIMO ACCESO</td>");
            strBodyBegin.Append("<th class='text-center'> FECHA DE CARGA DGAC</td>");
            strBodyBegin.Append("</tr>");

            strTable.Append(strBodyBegin.ToString());

            string color_fondo = "";
            int cont = 0;

            foreach (T_GENM_USUARIO obj in l_Usuario_Avsec)
            {
                //idx = obj.XID_PLAN_VIGI_ANUAL_DS.ToString() + "|" + obj.ID_ACTIVIDAD_PLANIFICADO.ToString() + "|" + obj.ID_INSPECCION_CUMPLIDO.ToString() + "|" + obj.ID_TIPO_INSPECCION.ToString() + "|" + obj.ID_COORDINACION_TECNICA.ToString();
                cont = cont + 1;

                if (obj.FLG_DIAS == 1)
                {
                    color_fondo = "#82E0AA";
                }
                else
                {
                    color_fondo = "#FF8066";
                }
                
                idx = obj.ID_USUARIO.ToString();

                strTableBody.Append("<tr class='tr_hover' style='background-color:" + color_fondo + ";' >");
                //strTableBody.Append("<td class='text-center'> <input  style='height:15px; width:15px;' type='checkbox' name='chkUsuarios[]' id='chkUsuarios[]'  value=" + idx + " /></td>");
                strTableBody.Append("<td class='text-center'>" + cont.ToString() + "</td>");                
                strTableBody.Append("<td class='text-left'>" + obj.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td class='text-left'>" + obj.FULLNAME_PERSONA_NATURAL.ToString() + "</td>");
                strTableBody.Append("<td class='text-left'>" + obj.LOGIN.ToString() + "</td>");
                strTableBody.Append("<td class='text-left'>" + obj.FECHA_LOGEO.ToString() + "</td>");
                strTableBody.Append("<td class='text-left'>" + obj.FECHA_CARGA.ToString() + "</td>");
                strTableBody.Append("</tr>");

                
            }

            strTable.Append(strTableBody.ToString());

            strBodyEnd.Append("</table>");
            strBodyEnd.Append("</div>");

            strTable.Append(strBodyEnd.ToString());

            //strTableFoot.Append("<div class='modal-footer'>");
            //strTableFoot.Append("<div class='btn-group'>");
            //strTableFoot.Append("<button type='button' class='btn btn-primary' id='btnEnviarCorreo'><span class='glyphicon glyphicon-floppy-save' aria-hidden='true'></span> Guardar Desaprobación</button>");
            //strTableFoot.Append("</div>");
            //strTableFoot.Append("</div>");

            //strTable.Append(strTableFoot.ToString());

            strTable.Append("</div>");



            return strTable;

        }

        public StringBuilder rptNotificacionAvsec(string Id_Giro, string Id_Persona_Juridica)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableGroupExtranjero = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();

            string idx = "";

            List<T_GENM_USUARIO> l_Usuario_Avsec = new T_GENM_USUARIO_DA().prd_rpt_noti_user_avsec(Id_Persona_Juridica);

            strBodyBegin.Append("<div class='col-md-12' align='center' style='overflow: auto;'>");
            strBodyBegin.Append("<div class='form-group'>");
            strBodyBegin.Append("<div align='center'>");
            strBodyBegin.Append("<b style='font-size: 16pt'>Listado de Usuarios</b><br><br>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("<table border='1' id='grid_Usuarios' class='tableContent'>");

            strBodyBegin.Append("<tr style='background-color: #D8D8D8;'>");
            strBodyBegin.Append("<th class='text-center'><a class='offsite' ><input style='height:15px; width:15px;'  type='checkbox'  id='ChbxUsuarioAll' checked /> </a></td>");
            strBodyBegin.Append("<th class='text-center'> N° </td>");
            strBodyBegin.Append("<th class='text-center'> EMPRESA </td>");
            strBodyBegin.Append("<th class='text-center'> PERSONA </td>");
            strBodyBegin.Append("<th class='text-center'> USUARIO </td>");
            strBodyBegin.Append("<th class='text-center'> CORREO</td>");            
            strBodyBegin.Append("</tr>");

            strTable.Append(strBodyBegin.ToString());

            string color_fondo = "";
            string checkeado = "";
            string casilla = "";
            int cont = 0;

            foreach (T_GENM_USUARIO obj in l_Usuario_Avsec)
            {
                idx = obj.ID_USUARIO.ToString() + "|" + obj.CORREO.ToString() + "|" + obj.ID_PERSONA_JURIDICA.ToString();
                cont = cont + 1;
                
                bool flg_email = DataUtil.IsValidEmail(obj.CORREO);
                if (flg_email)
                {
                    color_fondo = "#D7E5EA";
                    checkeado = " checked";
                    casilla = " <input  style='height:15px; width:15px;' type='checkbox' name='chkUsuarios[]' id='chkUsuarios[]' value='" + idx + "'" + checkeado + "/>"; 
                }
                else
                {
                    color_fondo = "#F96142";
                    checkeado = "";
                    casilla = "";
                    //items = items + cont + ";";                    
                }
               
                strTableBody.Append("<tr class='tr_hover' style='background-color:" + color_fondo + ";' >");
                strTableBody.Append("<td class='text-center'> " + casilla + "</td>");
                strTableBody.Append("<td class='text-center'>" + cont.ToString() + "</td>");
                strTableBody.Append("<td class='text-left'>" + obj.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td class='text-left'>" + obj.FULLNAME_PERSONA_NATURAL.ToString() + "</td>");
                strTableBody.Append("<td class='text-left'>" + obj.LOGIN.ToString() + "</td>");
                strTableBody.Append("<td class='text-left'>" + obj.CORREO.ToString() + "</td>");
                strTableBody.Append("</tr>");


            }

            strTable.Append(strTableBody.ToString());

            strBodyEnd.Append("</table>");
            strBodyEnd.Append("</div>");

            strTable.Append(strBodyEnd.ToString());

            //strTableFoot.Append("<div class='modal-footer'>");
            //strTableFoot.Append("<div class='btn-group'>");
            //strTableFoot.Append("<button type='button' class='btn btn-primary' id='btnEnviarCorreo'><span class='glyphicon glyphicon-floppy-save' aria-hidden='true'></span> Guardar Desaprobación</button>");
            //strTableFoot.Append("</div>");
            //strTableFoot.Append("</div>");

            //strTable.Append(strTableFoot.ToString());

            strTable.Append("</div>");



            return strTable;

        }

        public T_GENM_USUARIO prd_get_usuario_extranet(string XID_PERSONA_NATURAL)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuario_extranet(XID_PERSONA_NATURAL);
        }
        public List<T_GENM_USUARIO> prd_mail_inspector_ide(int Id_Inspector, int Id_Coordinacion_Tecnica)
        {
            return new T_GENM_USUARIO_DA().prd_mail_inspector_ide(Id_Inspector, Id_Coordinacion_Tecnica);
        }
        public List<T_GENM_USUARIO> prd_listar_usuario_no(int Id_Persona_Juridica)
        {
            return new T_GENM_USUARIO_DA().prd_listar_usuario_no(Id_Persona_Juridica);
        }
        public Dictionary<string, object> prd_update_user_general(T_GENM_USUARIO o_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_update_user_general(o_Usuario);
        }
        public List<T_GENM_USUARIO> prd_pagina_user_nav_ssp(string LOGIN, string Id_Persona_Juridica, int Id_Tipo_Suceso, int Id_Perfil)
        {
            return new T_GENM_USUARIO_DA().prd_pagina_user_nav_ssp(LOGIN, Id_Persona_Juridica, Id_Tipo_Suceso, Id_Perfil);
        }
        public List<T_GENM_USUARIO> prd_pagina_user_ssp(string LOGIN, string Id_Persona_Juridica, int Id_Tipo_Suceso, int Id_Perfil)
        {
            return new T_GENM_USUARIO_DA().prd_pagina_user_ssp(LOGIN, Id_Persona_Juridica, Id_Tipo_Suceso, Id_Perfil);
        }
        public List<T_GENM_USUARIO> prd_pagina_usuario_main(string LOGIN, int ID_PERFIL, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_USUARIO_DA().prd_pagina_usuario_main(LOGIN, ID_PERFIL, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_login_ssp(T_GENM_USUARIO o_GENM_USUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_inserta_login_ssp(o_GENM_USUARIO);
        }
        public T_GENM_USUARIO prd_get_usuario_login(int Id_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuario_login(Id_Usuario);
        }
        public Dictionary<string, object> prd_asignar_perfil(T_GENM_USUARIO o_GENM_USUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_asignar_perfil(o_GENM_USUARIO);
        }
        public List<T_GENM_USUARIO> prd_get_correo(string Id_Persona_Juridica, int Id_Perfil)
        {
            return new T_GENM_USUARIO_DA().prd_get_correo(Id_Persona_Juridica, Id_Perfil);
        }
        public List<T_GENM_USUARIO> prd_pagina_user_prevalidacion(string LOGIN, string Id_Persona_Juridica, int Id_Perfil)
        {
            return new T_GENM_USUARIO_DA().prd_pagina_user_prevalidacion(LOGIN, Id_Persona_Juridica, Id_Perfil);
        }
        public Dictionary<string, object> prd_inserta_login_prevalidacion(T_GENM_USUARIO o_GENM_USUARIO)
        {
            return new T_GENM_USUARIO_DA().prd_inserta_login_prevalidacion(o_GENM_USUARIO);
        }
        public T_GENM_USUARIO prd_get_usuario_login_prevalidacion(int Id_Usuario)
        {
            return new T_GENM_USUARIO_DA().prd_get_usuario_login_prevalidacion(Id_Usuario);
        }
        public List<T_GENM_USUARIO> prd_get_personal_rai(int Id_CT)
        {
            return new T_GENM_USUARIO_DA().prd_get_personal_rai(Id_CT);
        }
    }
}

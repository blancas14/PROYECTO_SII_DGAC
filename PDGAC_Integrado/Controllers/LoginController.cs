using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Models;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using UtilFactoria;
using CaptchaMvc.Attributes;
using CaptchaMvc.HtmlHelpers;
using CaptchaMvc.Interface;
using CaptchaMvc.Infrastructure;
using Entidades.Helpers;
using PDGAC_Integrado.Security;
using UtilesWeb;

namespace PDGAC_Integrado.Controllers
{
    public class LoginController : Controller
    {
        [AllowAnonymous]
        public ActionResult Index(bool flag=false)
        {
            ViewBag.flag = flag;
            return View();
        }

        [AllowAnonymous]
        public ActionResult Recover(bool flag = false,string auth="0")
        {
            ViewBag.flag = flag;
            ViewBag.auth = auth;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult Recover(string email)
        {
            bool flg_email = DataUtil.IsValidEmail(email);
            StringBuilder StrBody = new StringBuilder();


            if(flg_email)
            {
                T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                List<T_GENM_USUARIO> L_T_GENM_USUARIO = new List<T_GENM_USUARIO>();
                o_T_GENM_USUARIO.CORREO_USUARIO = email;
                L_T_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_pagina_RecoverLogin(o_T_GENM_USUARIO);
                

                if (L_T_GENM_USUARIO == null || L_T_GENM_USUARIO.Count()==0)
                {
                    ViewBag.flag = false;
                    ViewBag.auth = "1";
                }
                else
                {
                    //Enviamos informacion a su correo electrónico

                    StrBody.Append("<div>");
                    StrBody.Append("Buen dia Sr./Sra. " + L_T_GENM_USUARIO.First().FULLNAME_PERSONA_NATURAL + "<br>Se procedió a remitir los usuarios asociados a su correo electrónico. Se le recuerda tener actualizado sus datos personales, por ser de mucha importancia para la DGAC.");
                    StrBody.Append("</div>");

                    StrBody.Append("<div><br><br>");
                    StrBody.Append("<table border='1'>");
                    StrBody.Append("<tr style='background-color:#D1D1D1; text-align:center;'>");
                    StrBody.Append("<td>LOGIN</td>");
                    StrBody.Append("<td>PASSWORD</td>");
                    StrBody.Append("<td>RAZON SOCIAL</td>");
                    StrBody.Append("</tr>");

                    foreach (T_GENM_USUARIO obj in L_T_GENM_USUARIO)
                    {
                        StrBody.Append("<tr>");
                        StrBody.Append("<td>"+obj.LOGIN+"</td>");
                        StrBody.Append("<td>" + obj.PASSWORD + "</td>");
                        StrBody.Append("<td>" + obj.RAZON_SOCIAL + "</td>");
                        StrBody.Append("</tr>");
                    }
                    
                    StrBody.Append("</table>");
                    StrBody.Append("</div>");
                    StrBody.Append("<br><br><img src='http://www.mtc.gob.pe/images/logo.jpg' /><p><font size='3px'>Dirección General de Aeronáutica Civil<br /></font> </p>");

                    CCorreo correo = new CCorreo();
                    correo.EnviarCorreo_Recover(email, "RECUPERACION DE CONTRASEÑA", StrBody, "", "", "");


                    ViewBag.flag = true;
                    ViewBag.auth = "0";
                }

            }

            return View();
        }


        [AllowAnonymous]
        [HttpPost]
        public ActionResult Index(Login login)
        {

            bool valido = false;

            if (ModelState.IsValid)
            {

                if(login.flg_extranet)
                {
                    ViewBag.flag = true;
                    if (this.IsCaptchaValid("Captcha is not valid"))
                    {
                        valido = true;
                    }
                    else
                    {
                        ModelState.AddModelError("", "Verifique la imagen!");
                    }
                }
                else 
                {
                    ViewBag.flag = false;
                    valido = true;
                }


                if (valido)
                {

                    T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                    o_T_GENM_USUARIO.LOGIN = login.NombreUsuario;
                    o_T_GENM_USUARIO.PASSWORD = login.Clave;
                    o_T_GENM_USUARIO.FLG_EXTRANET = login.flg_extranet;

                    try
                    {
                        o_T_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_logym(o_T_GENM_USUARIO);
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", e.Message);

                        return View();
                    }

                    if (o_T_GENM_USUARIO != null)
                    {
                        o_T_GENM_USUARIO.AuthKey = CShrapEncryption.GenerateKey();

                        Session["oT_Genm_Personal"] = null;

                        if (o_T_GENM_USUARIO.FLAG_RESULT)
                        {
                            if (o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO)
                            {
                                try
                                {
                                    if (Variables.IsDevMode)
                                    {
                                        o_T_GENM_USUARIO.PUESTO_USUARIO = String.Empty;
                                        o_T_GENM_USUARIO.AREA_USUARIO = String.Empty;
                                        o_T_GENM_USUARIO.CORREO_USUARIO = String.Empty;
                                        o_T_GENM_USUARIO.FOTO_USUARIO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                                    }
                                    else
                                    {
                                        DirectoryEntry DomainUser = ValidDirectory.valDominio(login.NombreUsuario, login.Clave);
                                        o_T_GENM_USUARIO.PUESTO_USUARIO = DomainUser.Properties.Contains("title") == false ? String.Empty : DomainUser.Properties["title"][0].ToString().Trim().ToUpper();
                                        o_T_GENM_USUARIO.AREA_USUARIO = DomainUser.Properties.Contains("physicalDeliveryOfficeName") == false ? String.Empty : DomainUser.Properties["physicalDeliveryOfficeName"][0].ToString();
                                        o_T_GENM_USUARIO.CORREO_USUARIO = DomainUser.Properties.Contains("mail") == false ? String.Empty : DomainUser.Properties["mail"][0].ToString();
                                        o_T_GENM_USUARIO.FOTO_USUARIO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                                    }

                                    o_T_GENM_USUARIO.XCARGO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XCARGO, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XCOORDINACION_TECNICA = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XCOORDINACION_TECNICA, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.ID_USUARIO.ToString().Trim(), o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XID_TRABAJADOR = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XID_TRABAJADOR.ToString().Trim(), o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XID_PERSONAL_AERONAUTICO.ToString().Trim(), o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XID_EVALUADOR_PVE = CShrapEncryption.EncryptStringReturnNull(o_T_GENM_USUARIO.XID_EVALUADOR_PVE, o_T_GENM_USUARIO.AuthKey);

                                    Session["AuthAccount"] = o_T_GENM_USUARIO;

                                    try
                                    {
                                        // ESTANDARIZAR CON EL MODULO CTSIGController LUEGO RETIRAR LA VALIDACION IF
                                        if (VariablesWeb.ListaPerfilInformeOACI.Any())
                                        {
                                            Session["oT_Genm_Trabajador"] = new T_GENM_TRABAJADOR_LN().prd_Get_Trabajador(o_T_GENM_USUARIO.XID_TRABAJADOR);
                                        }
                                    }
                                    catch { } 

                                    FormsAuthentication.SetAuthCookie(login.NombreUsuario, true);

                                    Dictionary<string, object> resultMetrica = new Dictionary<string, object>();

                                    T_GENM_METRICA o_metrica = new T_GENM_METRICA();
                                    o_metrica.ID_USUARIO = DataUtil.ObjectToIntTryParse(o_T_GENM_USUARIO.ID_USUARIO);
                                    o_metrica.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(o_T_GENM_USUARIO.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);
                                    o_metrica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(o_T_GENM_USUARIO.ID_PERSONA_JURIDICA);
                                    o_metrica.FLG_USUARIO_INTERNO = o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO;
                                    o_metrica.ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(o_T_GENM_USUARIO.ID_USUARIO);
                                    o_metrica.FEC_REG = Variables.FechaHoy;
                                    o_metrica.FECHA_INGRESO = Variables.FechaHoy;

                                    resultMetrica = new T_GENM_METRICA_LN().prd_inserta_metrica(o_metrica);
                                    
                                    if (Convert.ToBoolean(resultMetrica["flag"]))
                                    //if(true)
                                    {
                                        return RedirectToAction("Index", "Main");
                                    }
                                    else
                                    {
                                        ModelState.AddModelError("", "Usuario o Clave incorrectas");
                                    }
                                    
                                }
                                catch (Exception e)
                                {
                                    ModelState.AddModelError("", "Usuario o Clave incorrectas");
                                }
                            }
                            else
                            {
                                if (CShrapEncryption.DecryptStrCnn(o_T_GENM_USUARIO.PASSWORD).Equals(login.Clave))
                                {
                                    o_T_GENM_USUARIO.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(o_T_GENM_USUARIO.XPERSONA_JURIDICA);
                                    o_T_GENM_USUARIO.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XPERSONA_JURIDICA, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XPERSONA_JURIDICA_OLD = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XPERSONA_JURIDICA_OLD, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XID_LOCAL_MEDICO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XID_LOCAL_MEDICO, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.ID_USUARIO.ToString().Trim(), o_T_GENM_USUARIO.AuthKey);

                                    Session["AuthAccount"] = o_T_GENM_USUARIO;
                                    o_T_GENM_USUARIO.PUESTO_USUARIO = "";
                                    o_T_GENM_USUARIO.AREA_USUARIO = "";
                                    o_T_GENM_USUARIO.CORREO_USUARIO = "";
                                    o_T_GENM_USUARIO.FOTO_USUARIO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();

                                    FormsAuthentication.SetAuthCookie(
                                     login.NombreUsuario, true);

                                    Dictionary<string, object> resultMetrica = new Dictionary<string, object>();

                                    T_GENM_METRICA o_metrica = new T_GENM_METRICA();
                                    o_metrica.ID_USUARIO = DataUtil.ObjectToIntTryParse(o_T_GENM_USUARIO.ID_USUARIO);
                                    o_metrica.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(o_T_GENM_USUARIO.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);
                                    o_metrica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(o_T_GENM_USUARIO.ID_PERSONA_JURIDICA);
                                    o_metrica.FLG_USUARIO_INTERNO = o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO;
                                    o_metrica.ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(o_T_GENM_USUARIO.ID_USUARIO);
                                    o_metrica.FEC_REG = Variables.FechaHoy;
                                    o_metrica.FECHA_INGRESO = Variables.FechaHoy;

                                    resultMetrica = new T_GENM_METRICA_LN().prd_inserta_metrica(o_metrica);

                                    if (Convert.ToBoolean(resultMetrica["flag"]))
                                    {
                                        return RedirectToAction("Index", "Main");
                                    }
                                    else
                                    {
                                        ModelState.AddModelError("", "Usuario o Clave incorrectas");
                                    }
                                    
                                }
                                else
                                {
                                    ModelState.AddModelError("", "Usuario o Clave incorrectas");
                                }
                            }

                        }
                        else
                        {
                            ModelState.AddModelError("", "Usuario Inactivo");
                        }

                    }
                    else
                    {
                        ModelState.AddModelError("", "Usuario o Clave incorrectas");
                    }

                }
            }
            else
            {
                ViewBag.flag = login.flg_extranet;
            }

            return View();
        }

        public ActionResult CerrarSesion() 
        {
            FormsAuthentication.SignOut();

            Session.Abandon();

            return RedirectToAction("Index");
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult Extranet(Login login)
        {
            if (ModelState.IsValid)
            {
                if (this.IsCaptchaValid("Captcha is not valid"))
                {

                    T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                    o_T_GENM_USUARIO.LOGIN = login.NombreUsuarioE;
                    o_T_GENM_USUARIO.PASSWORD = login.ClaveE;

                    try
                    {
                        o_T_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_logym(o_T_GENM_USUARIO);
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", e.Message);

                        return View();
                    }

                    if (o_T_GENM_USUARIO != null)
                    {
                        o_T_GENM_USUARIO.AuthKey = CShrapEncryption.GenerateKey();

                        Session["oT_Genm_Personal"] = null;

                        if (o_T_GENM_USUARIO.FLAG_RESULT)
                        {
                            if (o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO)
                            {
                                try
                                {
                                    
                                     DirectoryEntry DomainUser = ValidDirectory.valDominio(login.NombreUsuario, login.Clave);
                                     o_T_GENM_USUARIO.PUESTO_USUARIO = DomainUser.Properties.Contains("title") == false ? String.Empty : DomainUser.Properties["title"][0].ToString().Trim().ToUpper();
                                     o_T_GENM_USUARIO.AREA_USUARIO = DomainUser.Properties.Contains("physicalDeliveryOfficeName") == false ? String.Empty : DomainUser.Properties["physicalDeliveryOfficeName"][0].ToString();
                                     o_T_GENM_USUARIO.CORREO_USUARIO = DomainUser.Properties.Contains("mail") == false ? String.Empty : DomainUser.Properties["mail"][0].ToString();
                                     o_T_GENM_USUARIO.FOTO_USUARIO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                                    
                                    /*
                                    o_T_GENM_USUARIO.PUESTO_USUARIO = String.Empty;
                                    o_T_GENM_USUARIO.AREA_USUARIO = String.Empty;
                                    o_T_GENM_USUARIO.CORREO_USUARIO = String.Empty;
                                    o_T_GENM_USUARIO.FOTO_USUARIO = String.Empty;
                                    */

                                    o_T_GENM_USUARIO.XCARGO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XCARGO, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XCOORDINACION_TECNICA = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XCOORDINACION_TECNICA, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.ID_USUARIO.ToString().Trim(), o_T_GENM_USUARIO.AuthKey);

                                    Session["AuthAccount"] = o_T_GENM_USUARIO;

                                    FormsAuthentication.SetAuthCookie(
                                     login.NombreUsuario, true);

                                    return RedirectToAction("Index", "Main");
                                }
                                catch (Exception)
                                {
                                    ModelState.AddModelError("", "Usuario o Clave incorrectas");
                                }
                            }
                            else
                            {
                                if (CShrapEncryption.DecryptStrCnn(o_T_GENM_USUARIO.PASSWORD).Equals(login.ClaveE))
                                {
                                    o_T_GENM_USUARIO.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XPERSONA_JURIDICA, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XPERSONA_JURIDICA_OLD = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XPERSONA_JURIDICA_OLD, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XID_LOCAL_MEDICO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.XID_LOCAL_MEDICO, o_T_GENM_USUARIO.AuthKey);
                                    o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(o_T_GENM_USUARIO.ID_USUARIO.ToString().Trim(), o_T_GENM_USUARIO.AuthKey);

                                    Session["AuthAccount"] = o_T_GENM_USUARIO;
                                    o_T_GENM_USUARIO.PUESTO_USUARIO = "";
                                    o_T_GENM_USUARIO.AREA_USUARIO = "";
                                    o_T_GENM_USUARIO.CORREO_USUARIO = "";
                                    o_T_GENM_USUARIO.FOTO_USUARIO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();

                                    FormsAuthentication.SetAuthCookie(
                                     login.NombreUsuario, true);

                                    return RedirectToAction("Index", "Main");
                                }
                                else
                                {
                                    ModelState.AddModelError("", "Usuario o Clave incorrectas");
                                }
                            }

                        }
                        else
                        {
                            ModelState.AddModelError("", "Usuario Inactivo");
                        }

                    }
                    else
                    {
                        ModelState.AddModelError("", "Usuario o Clave incorrectas");
                    }

                }
                else
                {
                    ModelState.AddModelError("", "Verifique la imagen!");
                }
                

            }
            return RedirectToAction("Index", "Login", new { flg_extranet=true});
        }

        [AllowAnonymous]
        public ActionResult Extranet()
        {
            return View();
        }

        [UserSystem]
        public JsonResult KeepAlive()
        {
            return Json(String.Empty, JsonRequestBehavior.AllowGet);
        }

    }
}

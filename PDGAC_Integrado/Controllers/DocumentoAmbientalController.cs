using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class DocumentoAmbientalController : baseController
    {
        //
        // GET: /DocumentoAmbiental/

        [UserSystemAttribute]
        public ActionResult IndexOne(string Index = "")
        {
            T_GENM_DOCUMENTO_AMBIENTAL o_Documento = new T_GENM_DOCUMENTO_AMBIENTAL();

            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
            bool Flg_Empresa = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            o_Documento.ID_PERSONA_JURIDICA = Id_Empresa;
            o_Documento.ID_TIPO_FORMATO_AMBIENTAL = (int)EnumTipoFormatoAmbiental.Id_Tipo_I;

            o_Documento.ID_DOCUMENTO_AMBIENTAL = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Documento.FLG_EMPRESA = Flg_Empresa;
            o_Documento = new T_GENM_DOCUMENTO_AMBIENTAL_LN().prd_get_datos_doc_ambiental(o_Documento);

            o_Documento.FLG_EMPRESA = Flg_Empresa;

            return View("IndexOne", o_Documento);
        }

        [UserSystemAttribute]
        public ActionResult IndexTwo(string Index = "")
        {
            T_GENM_DOCUMENTO_AMBIENTAL o_Documento = new T_GENM_DOCUMENTO_AMBIENTAL();

            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
            bool Flg_Empresa = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            o_Documento.ID_PERSONA_JURIDICA = Id_Empresa;
            o_Documento.ID_TIPO_FORMATO_AMBIENTAL = (int)EnumTipoFormatoAmbiental.Id_Tipo_II;

            o_Documento.ID_DOCUMENTO_AMBIENTAL = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Documento.FLG_EMPRESA = Flg_Empresa;
            o_Documento = new T_GENM_DOCUMENTO_AMBIENTAL_LN().prd_get_datos_doc_ambiental(o_Documento);

            o_Documento.FLG_EMPRESA = Flg_Empresa;

            return View("IndexTwo", o_Documento);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDocumento(T_GENM_DOCUMENTO_AMBIENTAL o_T_GENM_DOCUMENTO_AMBIENTAL, List<T_GEND_INF_GENM_DOC_AMB> list_Informacion, List<T_GEND_ITEM_DOCUMETO_AMBIENTAL> list_Contenido)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
           
            string message = "";

            try
            {
                bool Flg_Empresa = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

                T_GENM_DOCUMENTO_AMBIENTAL o_DocumentoAmbiental = new T_GENM_DOCUMENTO_AMBIENTAL();

                if (Flg_Empresa)
                {
                    o_DocumentoAmbiental.ID_PERSONA_JURIDICA = o_T_GENM_DOCUMENTO_AMBIENTAL.ID_PERSONA_JURIDICA;
                }
                else
                {
                    o_DocumentoAmbiental.ID_PERSONA_JURIDICA = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                }

                o_DocumentoAmbiental.ID_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(o_T_GENM_DOCUMENTO_AMBIENTAL.ID_FORMATO_AMBIENTAL);
                o_DocumentoAmbiental.ID_TIPO_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(o_T_GENM_DOCUMENTO_AMBIENTAL.ID_TIPO_FORMATO_AMBIENTAL);
                o_DocumentoAmbiental.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_DOCUMENTO_AMBIENTAL.XID_AERODROMO.Split('^')[0]);
                o_DocumentoAmbiental.DESC_DEPARTAMENTO = DataUtil.ObjectToStringTryParse(o_T_GENM_DOCUMENTO_AMBIENTAL.DESC_DEPARTAMENTO);
                o_DocumentoAmbiental.FEC_REG = Variables.FechaHoy;
                o_DocumentoAmbiental.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_DocumentoAmbiental.FLG_ESTADO = true;

                //Informacion
                List<T_GEND_INF_GENM_DOC_AMB> l_Informacion = new List<T_GEND_INF_GENM_DOC_AMB>();

                if (list_Informacion != null)
                {
                    foreach (T_GEND_INF_GENM_DOC_AMB objInfo in list_Informacion)
                    {
                        T_GEND_INF_GENM_DOC_AMB o_Informacion = new T_GEND_INF_GENM_DOC_AMB();

                        o_Informacion.ID_INF_GENM_DOC_AMB = DataUtil.ObjectToIntTryParse(objInfo.ID_INF_GENM_DOC_AMB);
                        o_Informacion.ID_INFORMACION_AMBIENTAL = DataUtil.ObjectToIntTryParse(objInfo.ID_INFORMACION_AMBIENTAL);
                        o_Informacion.OBSERVACION = DataUtil.ObjectToStringTryParse(objInfo.OBSERVACION);
                        l_Informacion.Add(o_Informacion);
                    }

                }

                var xEleInformacion = new XElement("ROW",
                            from emp in l_Informacion
                            select new XElement("T_GEND_INF_GENM_DOC_AMB",
                                           new XElement("ID_INF_GENM_DOC_AMB", emp.ID_INF_GENM_DOC_AMB),
                                           new XElement("ID_INFORMACION_AMBIENTAL", emp.ID_INFORMACION_AMBIENTAL),
                                           new XElement("OBSERVACION", emp.OBSERVACION)
                                       ));

                //Contenido
                List<T_GEND_ITEM_DOCUMETO_AMBIENTAL> l_Contenido = new List<T_GEND_ITEM_DOCUMETO_AMBIENTAL>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_DOCUMETO_AMBIENTAL objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_DOCUMETO_AMBIENTAL o_Contenido = new T_GEND_ITEM_DOCUMETO_AMBIENTAL();


                        o_Contenido.ID_ITEM_DOCUMETO_AMBIENTAL = DataUtil.ObjectToIntTryParse(objContenido.ID_ITEM_DOCUMETO_AMBIENTAL);
                        o_Contenido.ID_CONTENIDO_FORMATO = DataUtil.ObjectToIntTryParse(objContenido.ID_CONTENIDO_FORMATO);
                        o_Contenido.ID_TIPO_IMPACTO_AMBIENTAL = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_IMPACTO_AMBIENTAL);
                        o_Contenido.ID_GRADO_AMBIENTAL = DataUtil.ObjectToIntTryParse(objContenido.ID_GRADO_AMBIENTAL);
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_DOCUMETO_AMBIENTAL",
                                           new XElement("ID_ITEM_DOCUMETO_AMBIENTAL", emp.ID_ITEM_DOCUMETO_AMBIENTAL),
                                           new XElement("ID_CONTENIDO_FORMATO", emp.ID_CONTENIDO_FORMATO),
                                           new XElement("ID_TIPO_IMPACTO_AMBIENTAL", emp.ID_TIPO_IMPACTO_AMBIENTAL),
                                           new XElement("ID_GRADO_AMBIENTAL", emp.ID_GRADO_AMBIENTAL),
                                           new XElement("OBSERVACION", emp.OBSERVACION)
                                       ));




                if (DataUtil.NullString(o_T_GENM_DOCUMENTO_AMBIENTAL.XID_DOCUMENTO_AMBIENTAL).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_DOCUMENTO_AMBIENTAL_LN().prd_insertar_docu_ambiental(o_DocumentoAmbiental, xEleInformacion, xEleContenido);
                }
                else
                {
                    o_DocumentoAmbiental.ID_DOCUMENTO_AMBIENTAL = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DOCUMENTO_AMBIENTAL.XID_DOCUMENTO_AMBIENTAL.Trim(), VariablesWeb.AuthKey));

                    result = new T_GENM_DOCUMENTO_AMBIENTAL_LN().prd_actualiza_docu_ambiental(o_DocumentoAmbiental, xEleInformacion, xEleContenido);
                }

                


            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                message = message,
                Id_Documento_Ambiental = CShrapEncryption.EncryptString(result["Id_Documento_Ambiental"].ToString(), VariablesWeb.AuthKey),                
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult Bandeja()
        {
            T_GENM_DOCUMENTO_AMBIENTAL o_Documento = new T_GENM_DOCUMENTO_AMBIENTAL();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_DOCUMENTO_AMBIENTAL_LN().prd_listar_empresa_ambiental();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_DOCUMENTO_AMBIENTAL_LN().prd_listar_empresa_ambiental().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Documento.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Documento.DESC_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            o_Documento.FLG_EMPRESA = flg_usuario;

            return View(o_Documento);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaFormato(int Id_Persona_Juridica = 0, int page = 0, int pageSize = 10)
        {

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            List<T_GENM_DOCUMENTO_AMBIENTAL> l_Lista = new List<T_GENM_DOCUMENTO_AMBIENTAL>();

            l_Lista = new T_GENM_DOCUMENTO_AMBIENTAL_LN().prd_bandeja_formato(Id_Persona_Juridica, page, pageSize);

            if (!flg_usuario)
            {
                l_Lista = l_Lista.Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
            }

            pageSize = l_Lista.Count == 0 ? 0 : l_Lista[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetAerodromo(string In_Persona_Juridica)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();

            try
            {
                l_Aerodromo = new T_MAE_AERODROMO_LN().prd_listar_aerodromo_amb(In_Persona_Juridica);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_Aerodromo = l_Aerodromo
            }, JsonRequestBehavior.AllowGet);

        }

    }
}

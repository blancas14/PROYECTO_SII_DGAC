using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class CentroMedicoAutorizadoController : baseController
    {
        [UserSystem]
        public ActionResult IndexCentroMedicoAutorizado()
        {
            T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN_LN().prd_detalle_res_eval_examen(0);

            return View("Index", o_GENM_RES_EVAL_EXAMEN);
        }

        [UserSystem]
        public ActionResult Index()
        {
            int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN_LN().prd_detalle_res_eval_examen(ID_PERSONA_JURIDICA);

            return View(o_GENM_RES_EVAL_EXAMEN);
        }

        //[UserSystemAttribute]
        //public ActionResult ListarPaciente(T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN, int page = 0, int pageSize = 10)
        //{
        //    List<T_GENM_PACIENTE> l_GENM_PACIENTE = new T_GENM_RES_EVAL_EXAMEN_LN().prd_pacientes_evaluados(o_GENM_RES_EVAL_EXAMEN, page, pageSize);

        //    pageSize = l_GENM_PACIENTE.Count == 0 ? 0 : l_GENM_PACIENTE[0].TotalVirtual;

        //    return Json(new { TOTAL = pageSize, DATA = l_GENM_PACIENTE }, JsonRequestBehavior.AllowGet);
        //}

        [UserSystem]
        public ActionResult ListarPaciente(T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN, int page = 1, int pageSize = 10)
        {
            List<T_GENM_PACIENTE> l_GENM_PACIENTE = new T_GENM_RES_EVAL_EXAMEN_LN().prd_pacientes_evaluados(o_GENM_RES_EVAL_EXAMEN, page, pageSize);

            pageSize = l_GENM_PACIENTE.Count == 0 ? 0 : l_GENM_PACIENTE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_PACIENTE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarEvaluacion(T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN_LN().prd_consulta_evaluacion(o_GENM_RES_EVAL_EXAMEN);

            return PartialView(l_GENM_RES_EVAL_EXAMEN);
        }

        [UserSystem]
        public ActionResult ListarExamen(int ID_LOCAL_MEDICO, string EVAL_NRO_FICHA, string FLG_EVALUACION)
        {
            List<T_GENM_RESULTADO_EXAMEN> l_GENM_RESULTADO_EXAMEN = new T_GENM_RES_EVAL_EXAMEN_LN().prd_consulta_examen(ID_LOCAL_MEDICO, EVAL_NRO_FICHA, FLG_EVALUACION);

            return PartialView(l_GENM_RESULTADO_EXAMEN);
        }

        [UserSystem]
        public ActionResult IndexCarga()
        {
            T_GENM_FAP o_T_GENM_FAP = new T_GENM_FAP();

            return View(o_T_GENM_FAP);
        }

        [UserSystem]
        [AjaxOnly]
        public JsonResult ListarArchivosEvalMedico(int page = 1, int pageSize = 10)
        {
            string local_medico = VariablesWeb.oT_Genm_Usuario.XID_LOCAL_MEDICO.Trim();

            List<T_GENM_FAP> l_GENM_FAP = new T_GENM_FAP_LN().prd_sel_pag_fap(local_medico, page, pageSize);

            pageSize = l_GENM_FAP.Count == 0 ? 0 : l_GENM_FAP[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_FAP }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaCentroMedico"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta
                    ;

                //string Ruta_Documento = @"\\100600-0011\d$\DOCUMENTO_CENTROMEDICO";


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + Archivo.FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    return false;
                }

                message = Ruta_Documento;

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        [HttpPost]
        public JsonResult FileData(HttpPostedFileBase DOCUMENTO_ADJUNTO)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultTemporal = new Dictionary<string, object>();
            Dictionary<string, object> resultFap = new Dictionary<string, object>();
            Dictionary<string, object> resultFapError = new Dictionary<string, object>();
            Dictionary<string, object> resultPaciente = new Dictionary<string, object>();
            Dictionary<string, object> resultResulEvaluacion = new Dictionary<string, object>();
            Dictionary<string, object> resultResulExamen = new Dictionary<string, object>();
            Dictionary<string, object> listaCentroMed = new Dictionary<string, object>();

            bool rpta = false;
            StringBuilder Str = new StringBuilder();

            try
            {
                string XCODIGO = Guid.NewGuid().ToString();

                string messagearchivo = "";

                string local_medico = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_LOCAL_MEDICO.Trim(), VariablesWeb.AuthKey);

                if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out messagearchivo))
                {

                    int delimeter = 9;
                    int num_registro = 0;
                    string nombreLocal = "";
                    string XLOCAL = "";
                    string mensajeErrorTemporal = "";
                    int num_procesados = 0;
                    int num_errados = 0;

                    char _delimeter = Convert.ToChar(delimeter);

                    List<int> l_Id_Local_Medico = new List<int>();

                    //string fileName = @"C:\Users\isoto\Desktop\txt\LOPP.txt";
                    string fileName = messagearchivo;

                    FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                    //StreamReader streamReader = new StreamReader(stream);
                    StreamReader streamReader = new StreamReader(stream, System.Text.Encoding.UTF8);

                    string lineMed = "";
                    while ((lineMed = streamReader.ReadLine()) != null)
                    {

                        int contadorMed = lineMed.ToString().Trim().Count();

                        if (contadorMed == 0)
                        {
                            break;
                        }

                        string[] tablaSplitMed = lineMed.Split(_delimeter);


                        if (tablaSplitMed[17].ToString().Trim() != local_medico)
                        {


                            l_Id_Local_Medico.Add(Convert.ToInt32(tablaSplitMed[17].ToString().Trim()));
                        }

                    }
                    streamReader.Close();



                    if (l_Id_Local_Medico.Count() > 0)
                    {

                        bool archivodelete = DeleteArchivoFisico(fileName);

                        if (archivodelete)
                        {
                            listaCentroMed.Add("*", "No se puede cargar el archivo porque el local del centro médico ingresado no es el correcto");
                            return Json(new
                            {
                                rpta = false,
                                errores = listaCentroMed
                            }, JsonRequestBehavior.AllowGet);
                        }



                    }
                    else
                    {
                        T_GENM_FAP o_TGENM_FAP = new T_GENM_FAP();
                        o_TGENM_FAP.NOMBRE_FAP = DOCUMENTO_ADJUNTO.FileName;
                        o_TGENM_FAP.FEC_REG = Variables.FechaHoy;
                        o_TGENM_FAP.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_TGENM_FAP.FLG_ESTADO = true;
                        o_TGENM_FAP.RUTA_ARCHIVO = messagearchivo;
                        o_TGENM_FAP.XID_LOCAL_MEDICO = VariablesWeb.oT_Genm_Usuario.XID_LOCAL_MEDICO.Trim();
                        resultFap = new T_GENM_FAP_LN().prd_inserta_fap(o_TGENM_FAP);

                        if (!Convert.ToBoolean(resultFap["flag"]))
                        {
                            lista.Add("*", resultFap["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }

                        string NUM_ALEATORIO = new T_GENM_CENTRO_MEDICO_AUTORIZADO_LN().prd_aleatorio_eval_medica();
                        //string NUM_ALEATORIO = "1000";

                        FileStream streamx = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                        StreamReader streamReaderx = new StreamReader(streamx, System.Text.Encoding.UTF7);
                        //StreamReader streamReaderx = new StreamReader(streamx); 

                        string line = "";
                        while ((line = streamReaderx.ReadLine()) != null)
                        {
                            int contador = line.ToString().Trim().Count();

                            if (contador == 0)
                            {
                                break;
                            }

                            string[] tablaSplit = line.Split(_delimeter);


                            num_registro = num_registro + 1;

                            mensajeErrorTemporal = (validandoTemporal(tablaSplit));

                            if (mensajeErrorTemporal == "")
                            {

                                XLOCAL = CShrapEncryption.EncryptString(tablaSplit[17].ToString().Trim(), VariablesWeb.AuthKey);

                                T_MAE_LOCAL_MEDICO l_T_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO();
                                l_T_MAE_LOCAL_MEDICO.XID_LOCAL_MEDICO = XLOCAL;
                                l_T_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO_LN().prd_det_local_medico(l_T_MAE_LOCAL_MEDICO);

                                nombreLocal = l_T_MAE_LOCAL_MEDICO.DESCRIPCION;

                                T_GENM_CENTRO_MEDICO_AUTORIZADO o_T_GENM_CENTRO_MEDICO_AUTORIZADO = new T_GENM_CENTRO_MEDICO_AUTORIZADO();

                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PACALEATORIO = NUM_ALEATORIO;
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_APELLIDO_PATERNO = tablaSplit[0].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_APELLIDO_MATERNO = tablaSplit[1].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_NOMBRES = tablaSplit[2].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_FEC_NAC = Convert.ToDateTime(tablaSplit[3].ToString().Trim());
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_LUGAR_NAC = tablaSplit[4].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_NACIONALIDAD = tablaSplit[5].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_DIRECCION = tablaSplit[6].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_TELEFONO = tablaSplit[7].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_CELULAR = tablaSplit[8].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_GRUPO_SANGUINEO = tablaSplit[9].ToString().Trim();

                                if (o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_GRUPO_SANGUINEO.IndexOf('-') < 0)
                                {
                                    o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_GRUPO_SANGUINEO += "+";
                                }

                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_COLOR_CABELLO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[10].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_COLOR_OJOS = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[11].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_FISICO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[12].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_SEXO = tablaSplit[13].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_DOCUMENTO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[14].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_NUMERO_DOCUMENTO = tablaSplit[15].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.EVAL_NRO_FICHA = tablaSplit[16].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_LOCAL_MEDICO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[17].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.COD_EXAMEN = tablaSplit[18].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.FLG_EVALUACION = tablaSplit[19].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_MOTIVO_EVA_LIC = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[20].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_CLASE = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[21].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_LICENCIA = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[22].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_RESULTADO_EXAMEN = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[23].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_RESTRICCION_MEDICA = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[24].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.NUM_HISTORIA_CLINICA = tablaSplit[25].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.FEC_EVALUACION = Convert.ToDateTime(tablaSplit[26].ToString().Trim());
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.OBS_EXAMEN = tablaSplit[27].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.OBS_EVALUACION = tablaSplit[28].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_RESULTADO_EVALUACION = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[29].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.OBS_ALERGIA = tablaSplit[30].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.OBS_SANIDAD = tablaSplit[31].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_TALLA = tablaSplit[32].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_PESO = tablaSplit[33].ToString().Trim();
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_MEDICO_EVALUADOR = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[34].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_CONTROL_MEDICO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[35].ToString().Trim()));
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.FEC_VENCIMIENTO = Convert.ToDateTime(tablaSplit[36].ToString().Trim());
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.NOM_ARCHIVOTXT = DOCUMENTO_ADJUNTO.FileName;
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.FEC_REG = Variables.FechaHoy;
                                o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                                resultTemporal = new T_GENM_CENTRO_MEDICO_AUTORIZADO_LN().prd_insert_tmp_eval_med(o_T_GENM_CENTRO_MEDICO_AUTORIZADO);

                                if (!Convert.ToBoolean(resultTemporal["flag"]))
                                {
                                    lista.Add("*", resultTemporal["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                                if (tablaSplit[14].ToString().Trim() != "0")
                                {
                                    T_GENM_PACIENTE o_T_Paciente = new T_GENM_PACIENTE();

                                    o_T_Paciente.PAC_APELLIDO_PATERNO = tablaSplit[0].ToString().Trim();
                                    o_T_Paciente.PAC_APELLIDO_MATERNO = tablaSplit[1].ToString().Trim();
                                    o_T_Paciente.PAC_NOMBRES = tablaSplit[2].ToString().Trim();
                                    o_T_Paciente.PAC_FEC_NAC = Convert.ToDateTime(tablaSplit[3].ToString().Trim());
                                    o_T_Paciente.PAC_LUGAR_NAC = tablaSplit[4].ToString().Trim();
                                    o_T_Paciente.PAC_NACIONALIDAD = tablaSplit[5].ToString().Trim();
                                    o_T_Paciente.PAC_DIRECCION = tablaSplit[6].ToString().Trim();
                                    o_T_Paciente.PAC_TELEFONO = tablaSplit[7].ToString().Trim();
                                    o_T_Paciente.PAC_CELULAR = tablaSplit[8].ToString().Trim();
                                    o_T_Paciente.PAC_GRUPO_SANGUINEO = tablaSplit[9].ToString().Trim();

                                    if (o_T_Paciente.PAC_GRUPO_SANGUINEO.IndexOf('-') < 0)
                                    {
                                        o_T_Paciente.PAC_GRUPO_SANGUINEO += "+";
                                    }

                                    o_T_Paciente.ID_COLOR_CABELLO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[10].ToString().Trim()));
                                    o_T_Paciente.ID_COLOR_OJOS = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[11].ToString().Trim()));
                                    o_T_Paciente.ID_TIPO_FISICO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[12].ToString().Trim()));
                                    o_T_Paciente.PAC_SEXO = tablaSplit[13].ToString().Trim();
                                    o_T_Paciente.ID_TIPO_DOCUMENTO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[14].ToString().Trim()));
                                    o_T_Paciente.PAC_NUMERO_DOCUMENTO = tablaSplit[15].ToString().Trim();
                                    o_T_Paciente.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Paciente.FEC_REG = Variables.FechaHoy;
                                    o_T_Paciente.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Paciente.FEC_ACT = Variables.FechaHoy;

                                    resultPaciente = new T_GENM_PACIENTE_LN().prd_inserta_paciente(o_T_Paciente);

                                    if (!Convert.ToBoolean(resultPaciente["flag"]))
                                    {
                                        lista.Add("*", resultPaciente["message"].ToString());
                                        return Json(new
                                        {
                                            rpta = false,
                                            errores = lista
                                        }, JsonRequestBehavior.AllowGet);
                                    }
                                    //int ID_PACIENTE = Convert.ToInt32(resultPaciente["Id_Paciente"].ToString());

                                }

                                if (ValidandoEvaluacionExiste(Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[16].ToString().Trim())), Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[17].ToString().Trim())), tablaSplit[19].ToString().Trim(), NUM_ALEATORIO) == true)
                                {
                                    T_GEND_FAP_ERROR o_TGEND_FAP_ERROR = new T_GEND_FAP_ERROR();

                                    o_TGEND_FAP_ERROR.DESCRIPCION_ERROR = "LA EVALUACIÓN YA EXISTE";
                                    o_TGEND_FAP_ERROR.FEC_REG = Variables.FechaHoy;
                                    o_TGEND_FAP_ERROR.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_TGEND_FAP_ERROR.FLG_ESTADO = true;
                                    o_TGEND_FAP_ERROR.NUM_HISTORIA_CLINICA = tablaSplit[25].ToString().Trim();
                                    o_TGEND_FAP_ERROR.NUM_REGISTRO = num_registro;
                                    o_TGEND_FAP_ERROR.XID_FAP = CShrapEncryption.EncryptString(resultFap["Id_Fap"].ToString().Trim(), VariablesWeb.AuthKey);
                                    resultFapError = new T_GEND_FAP_ERROR_LN().prd_inserta_fap_error(o_TGEND_FAP_ERROR);

                                    if (!Convert.ToBoolean(resultFapError["flag"]))
                                    {
                                        lista.Add("*", resultFapError["message"].ToString());
                                        return Json(new
                                        {
                                            rpta = false,
                                            errores = lista
                                        }, JsonRequestBehavior.AllowGet);
                                    }

                                    num_errados = num_errados + 1;
                                }
                                else
                                {
                                    if (!ValidandoEvaluacionExisteOne(Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[16].ToString().Trim())), Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[17].ToString().Trim())), tablaSplit[19].ToString().Trim(), NUM_ALEATORIO))
                                    {
                                        T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();

                                        o_T_GENM_RES_EVAL_EXAMEN.EVAL_NRO_FICHA = tablaSplit[16].ToString().Trim();
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_LOCAL_MEDICO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[17].ToString().Trim()));
                                        o_T_GENM_RES_EVAL_EXAMEN.FLG_EVALUACION = tablaSplit[19].ToString().Trim();
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_TIPO_MOTIVO_EVA_LIC = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[20].ToString().Trim()));
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_TIPO_CLASE = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[21].ToString().Trim()));
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_TIPO_LICENCIA = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[22].ToString().Trim()));
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_RESTRICCION_MEDICA = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[24].ToString().Trim()));
                                        o_T_GENM_RES_EVAL_EXAMEN.NUM_HISTORIA_CLINICA = tablaSplit[25].ToString().Trim();
                                        o_T_GENM_RES_EVAL_EXAMEN.FEC_EVALUACION = Convert.ToDateTime(tablaSplit[26].ToString().Trim());
                                        o_T_GENM_RES_EVAL_EXAMEN.OBS_EVALUACION = tablaSplit[28].ToString().Trim();
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_RESULTADO_EVALUACION = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[29].ToString().Trim()));
                                        o_T_GENM_RES_EVAL_EXAMEN.OBS_ALERGIA = tablaSplit[30].ToString().Trim();
                                        o_T_GENM_RES_EVAL_EXAMEN.OBS_SANIDAD = tablaSplit[31].ToString().Trim();
                                        o_T_GENM_RES_EVAL_EXAMEN.PAC_TALLA = tablaSplit[32].ToString().Trim();
                                        o_T_GENM_RES_EVAL_EXAMEN.PAC_PESO = tablaSplit[33].ToString().Trim();
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_MEDICO_EVALUADOR = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[34].ToString().Trim()));
                                        o_T_GENM_RES_EVAL_EXAMEN.FEC_VENCIMIENTO = Convert.ToDateTime(tablaSplit[36].ToString().Trim());
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_PACIENTE = Convert.ToInt32(resultPaciente["Id_Paciente"].ToString());
                                        o_T_GENM_RES_EVAL_EXAMEN.FEC_REG = Variables.FechaHoy;
                                        o_T_GENM_RES_EVAL_EXAMEN.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        o_T_GENM_RES_EVAL_EXAMEN.XCODIGO = XCODIGO;

                                        resultResulEvaluacion = new T_GENM_RES_EVAL_EXAMEN_LN().prd_insert_res_eval_exam(o_T_GENM_RES_EVAL_EXAMEN);

                                        if (!Convert.ToBoolean(resultResulEvaluacion["flag"]))
                                        {
                                            lista.Add("*", resultResulEvaluacion["message"].ToString());
                                            return Json(new
                                            {
                                                rpta = false,
                                                errores = lista
                                            }, JsonRequestBehavior.AllowGet);
                                        }
                                    }

                                    if (ValidandoExamenExiste(Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[16].ToString().Trim())), Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[17].ToString().Trim())), tablaSplit[19].ToString().Trim(), tablaSplit[18].ToString().Trim(), NUM_ALEATORIO) == true)
                                    {
                                        T_GEND_FAP_ERROR o_TGEND_FAP_ERROR = new T_GEND_FAP_ERROR();

                                        o_TGEND_FAP_ERROR.DESCRIPCION_ERROR = "LA EXAMEN YA EXISTE";
                                        o_TGEND_FAP_ERROR.FEC_REG = Variables.FechaHoy;
                                        o_TGEND_FAP_ERROR.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        o_TGEND_FAP_ERROR.FLG_ESTADO = true;
                                        o_TGEND_FAP_ERROR.NUM_HISTORIA_CLINICA = tablaSplit[25].ToString().Trim();
                                        o_TGEND_FAP_ERROR.NUM_REGISTRO = num_registro;
                                        o_TGEND_FAP_ERROR.XID_FAP = CShrapEncryption.EncryptString(resultFap["Id_Fap"].ToString().Trim(), VariablesWeb.AuthKey);
                                        resultFapError = new T_GEND_FAP_ERROR_LN().prd_inserta_fap_error(o_TGEND_FAP_ERROR);

                                        if (!Convert.ToBoolean(resultFapError["flag"]))
                                        {
                                            lista.Add("*", resultFapError["message"].ToString());
                                            return Json(new
                                            {
                                                rpta = false,
                                                errores = lista
                                            }, JsonRequestBehavior.AllowGet);
                                        }

                                        num_errados = num_errados + 1;
                                    }
                                    else
                                    {
                                        T_GENM_RESULTADO_EXAMEN o_T_GENM_RESULTADO_EXAMEN = new T_GENM_RESULTADO_EXAMEN();


                                        o_T_GENM_RESULTADO_EXAMEN.EVAL_NRO_FICHA = tablaSplit[16].ToString().Trim();
                                        o_T_GENM_RESULTADO_EXAMEN.ID_LOCAL_MEDICO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[17].ToString().Trim()));
                                        o_T_GENM_RESULTADO_EXAMEN.FLG_EVALUACION = tablaSplit[19].ToString().Trim();
                                        o_T_GENM_RESULTADO_EXAMEN.COD_EXAMEN = tablaSplit[18].ToString().Trim();
                                        o_T_GENM_RESULTADO_EXAMEN.ID_TIPO_RESULTADO_EXAMEN = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[23].ToString().Trim()));
                                        o_T_GENM_RESULTADO_EXAMEN.OBS_EXAMEN = tablaSplit[27].ToString().Trim();
                                        o_T_GENM_RESULTADO_EXAMEN.ID_TIPO_CONTROL_MEDICO = Convert.ToInt32(DataUtil.ObjectToInt32(tablaSplit[35].ToString().Trim()));
                                        o_T_GENM_RESULTADO_EXAMEN.FEC_REG = Variables.FechaHoy;
                                        o_T_GENM_RESULTADO_EXAMEN.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                                        resultResulExamen = new T_GENM_RESULTADO_EXAMEN_LN().prd_inserta_resultado_exam(o_T_GENM_RESULTADO_EXAMEN);

                                        if (!Convert.ToBoolean(resultResulExamen["flag"]))
                                        {
                                            lista.Add("*", resultResulExamen["message"].ToString());
                                            return Json(new
                                            {
                                                rpta = false,
                                                errores = lista
                                            }, JsonRequestBehavior.AllowGet);
                                        }

                                        num_procesados = num_procesados + 1;

                                    }

                                }

                            }
                            else
                            {

                                /*
                                List<string> errorMensaje = new List<string>();

                                foreach (var item in mensajeErrorTemporal.Split('|'))
                                {*/

                                T_GEND_FAP_ERROR o_TGEND_FAP_ERROR = new T_GEND_FAP_ERROR();

                                //o_TGEND_FAP_ERROR.DESCRIPCION_ERROR = item;
                                o_TGEND_FAP_ERROR.DESCRIPCION_ERROR = mensajeErrorTemporal;
                                o_TGEND_FAP_ERROR.FEC_REG = Variables.FechaHoy;
                                o_TGEND_FAP_ERROR.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_TGEND_FAP_ERROR.FLG_ESTADO = true;
                                o_TGEND_FAP_ERROR.NUM_HISTORIA_CLINICA = tablaSplit[25].ToString().Trim();
                                o_TGEND_FAP_ERROR.NUM_REGISTRO = num_registro;
                                o_TGEND_FAP_ERROR.XID_FAP = CShrapEncryption.EncryptString(resultFap["Id_Fap"].ToString().Trim(), VariablesWeb.AuthKey);
                                resultFapError = new T_GEND_FAP_ERROR_LN().prd_inserta_fap_error(o_TGEND_FAP_ERROR);

                                if (!Convert.ToBoolean(resultFapError["flag"]))
                                {
                                    lista.Add("*", resultFapError["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                                num_errados = num_errados + 1;

                                //}

                                //string[] mensaje = mensajeErrorTemporal.Split('|');
                                /*
                                List<string> lst = new List<string>();
                                lst.AddRange(Mensaje);
                                 * */
                                //List<string> errorMensaje = ((string[])mensaje).ToList();
                            }


                        }
                        streamReaderx.Close();
                        //lines = list.ToArray();


                        o_TGENM_FAP.TOTAL_REGISTRO = num_registro;
                        o_TGENM_FAP.TOTAL_REGISTRO_PROCESS = num_procesados;
                        o_TGENM_FAP.TOTAL_ERROR = num_errados;
                        o_TGENM_FAP.FEC_ACT = Variables.FechaHoy;
                        o_TGENM_FAP.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_TGENM_FAP.FLG_ESTADO = true;
                        o_TGENM_FAP.XID_FAP = CShrapEncryption.EncryptString(resultFap["Id_Fap"].ToString().Trim(), VariablesWeb.AuthKey);
                        resultFap = new T_GENM_FAP_LN().prd_actualiza_fap(o_TGENM_FAP);

                        if (Convert.ToBoolean(resultFap["flag"]))
                        {

                            rpta = true;
                            Str = new T_GENM_FAP_LN().prd_sel_procesados_eval_medica(o_TGENM_FAP);
                            CCorreo mail = new CCorreo();
                            List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_FAP_LN().prd_mail_eval_medico();
                            StringBuilder MailBody = new T_GENM_FAP_LN().prd_mail_evaluacion_medica(o_TGENM_FAP, nombreLocal);
                            mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "Resultado del Proceso del Archivo: " + DOCUMENTO_ADJUNTO.FileName, MailBody, "", "", "");

                            // 06-08-2019: Alerta de examen medico NO APTOS
                            StringBuilder MailBodyNoApto = new T_GENM_FAP_LN().prd_mail_evaluacion_medica_no_apto(XCODIGO, nombreLocal);
                            if (!string.IsNullOrWhiteSpace(MailBodyNoApto.ToString()))
                            {
                                mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "Evaluaciones Medicas No Apto", MailBodyNoApto, "", "", "");
                                //mail.EnviarCorreoDS("accallo@mtc.gob.pe", "Evaluaciones Medicas No Apto", MailBodyNoApto, "", "", "");
                            }
                        }
                        else
                        {
                            lista.Add("*", resultFap["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }

                    }


                }
                else
                {
                    lista.Add("*", messagearchivo);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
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
                rpta = rpta,
                Str = Str.ToString().Trim()
            }, JsonRequestBehavior.AllowGet);
        }



        public string validandoTemporal(string[] tablaSplit)
        {

            string message = "";

            //Validando que sean los 37 datos pedidos
            if (tablaSplit.Length.ToString() != "37")
            {
                message = "La línea presenta " + tablaSplit.Length.ToString() + " datos y debe contener 37 incluyendo datos nulos o vacíos";
                return message;
            }
            /**** CODIGOS DEL PACIENTE *******/
            if (tablaSplit[0].ToString().Trim() == "")
            {
                message = "Falta ingresar el Apellido Paterno";
                return message;
            }
            if (tablaSplit[2].ToString().Trim() == "")
            {
                message = "Falta ingresar el Nombre";
                return message;
            }
            if (tablaSplit[3].ToString().Trim() == "")
            {
                message = "Falta ingresar la fecha de nacimiento";
                return message;

            }
            if (tablaSplit[4].ToString().Trim() == "")
            {
                message += "Falta ingresar el lugar de nacimiento";
                return message;

            }
            if (tablaSplit[5].ToString().Trim() == "")
            {
                message = "Falta ingresar la nacionalidad";
                return message;

            }
            if (tablaSplit[6].ToString().Trim() == "")
            {
                message = "Falta ingresar la direccíon del postulante";
                return message;

            }
            if (tablaSplit[9].ToString().Trim() == "")
            {
                message = "Falta ingresar el tipo de sangre del postulante";
                return message;

            }
            if (tablaSplit[10].ToString().Trim() == "")
            {
                message = "Falta ingresar el tipo de cabello del postulante";
                return message;

            }
            if (ValidandoTablas("T_MAE_COLOR_CABELLO", "ID_COLOR_CABELLO", tablaSplit[10].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los colores de cabello";
                return message;

            }
            if (tablaSplit[11].ToString().Trim() == "")
            {
                message = "Falta ingresar el tipo de color de ojos";
                return message;

            }
            if (ValidandoTablas("T_MAE_COLOR_OJOS", "ID_COLOR_OJOS", tablaSplit[11].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los colores de ojo";
                return message;

            }
            if (tablaSplit[12].ToString().Trim() == "")
            {
                message = "Falta ingresar el código de la contextura física";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_FISICO", "ID_TIPO_FISICO", tablaSplit[12].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en la contextura física";
                return message;

            }
            if (tablaSplit[13].ToString().Trim() == "")
            {
                message = "Falta ingresar el tipo de sexo";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_GENERO", "ABREVIATURA", tablaSplit[13].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los tipo de sexo";
                return message;

            }
            if (tablaSplit[14].ToString().Trim() == "")
            {
                message = "Falta ingresar el tipo de documento";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_DOCUMENTO", "ID_HOSPITAL", tablaSplit[14].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los tipo de documento";
                return message;

            }
            if ((tablaSplit[15].ToString().Trim() == "" && tablaSplit[15].ToString().Trim() != "0") || (tablaSplit[15].ToString().Trim() == "0"))
            {
                message = "Falta ingresar el número de documento";
                return message;
            }
            if (tablaSplit[14].ToString().Trim() == "1" && tablaSplit[15].Length.ToString() != "8")
            {
                message = "El número de documento del DNI debe ser 8 dígitos";
                return message;
            }


            /**** CODIGOS DE EVALUACION DE LA FICHA *******/

            if (tablaSplit[16].ToString().Trim() == "")
            {
                message = "Falta ingresar el número de ficha";
                return message;

            }
            if (tablaSplit[17].ToString().Trim() == "")
            {
                message = "Falta ingresar el código del Local del Centro Médico";
                return message;

            }
            if (ValidandoTablas("T_MAE_LOCAL_MEDICO", "ID_LOCAL_MEDICO", tablaSplit[17].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los centros medicos";
                return message;

            }
            if (tablaSplit[18].ToString().Trim() == "")
            {
                message = "Falta ingresar el código del examen realizado";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_EXAMEN_MEDICO", "ABREVIATURA", tablaSplit[18].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado como Examen";
                return message;

            }
            if (tablaSplit[19].ToString().Trim() == "")
            {
                message = "Falta ingresar el número flag (número de veces del envío de los datos de la evaluación del postulante)";
                return message;

                //mensaje flag este entra 0 en primer insert con actualizacion se pone en 1 en 1
            }

            /**** VALIDACION LA PRIMARIAS SE REPITEN *******/

            if (tablaSplit[20].ToString().Trim() == "")
            {
                message = "Falta ingresar el código de evaluación";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_MOTIVO_EVA_LIC", "ID_TIPO_MOTIVO_EVA_LIC", tablaSplit[20].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los registro de evaluación";
                return message;

            }
            if (tablaSplit[21].ToString().Trim() == "")
            {
                message = "Falta ingresar el código de la CLASE";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_CLASE", "ID_TIPO_CLASE", tablaSplit[21].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los tipos de clase";
                return message;

            }
            if (tablaSplit[22].ToString().Trim() == "")
            {
                message = "Falta ingresar el Tipo de Licencia a tramitar";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_LICENCIA", "ID_TIPO_LICENCIA", tablaSplit[22].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los tipos de licencia";
                return message;

            }
            if (tablaSplit[23].ToString().Trim() == "")
            {
                message = "Falta ingresar el código de resultado del examen";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_RESULTADO_EXAMEN", "ID_TIPO_RESULTADO_EXAMEN", tablaSplit[23].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los resultados de examen";
                return message;

            }
            if (tablaSplit[25].ToString().Trim() == "")
            {
                message = "Falta ingresar el número de la Historia clinica del postulante";
                return message;

            }
            if (tablaSplit[26].ToString().Trim() == "")
            {
                message = "Falta ingresar la fecha de evaluación";
                return message;
            }
            if (tablaSplit[29].ToString().Trim() == "")
            {
                message = "Falta ingresar el resultado de la evaluación";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_RESULTADO_EXAMEN", "ID_TIPO_RESULTADO_EXAMEN", tablaSplit[23].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los resultados de examen";
                return message;

            }
            //if (tablaSplit[32].ToString().Trim() == "")
            //{
            //    message = "Falta ingresar la talla del postulante";
            //    return message;
            //}
            if (!Regex.IsMatch(tablaSplit[32].ToString().Trim(), @"^-?(0|[1-9]\d{0,3})([,\.]\d{1,2})?$"))
            {
                message = "Falta ingresar la talla del postulante";
                return message;
            }
            //if (tablaSplit[33].ToString().Trim() == "")
            //{
            //    message = "Falta ingresar el peso del postulante";
            //    return message; 
            //}
            if (!Regex.IsMatch(tablaSplit[33].ToString().Trim(), @"^-?(0|[1-9]\d{0,3})([,\.]\d{1,2})?$"))
            {
                message = "Falta ingresar el peso del postulante";
                return message;

            }
            if (tablaSplit[34].ToString().Trim() == "")
            {
                message = "Falta ingresar el código del médico";
                return message;

            }
            if (ValidandoTablas("T_MAE_MEDICO_EVALUADOR", "ID_MEDICO_EVALUADOR", tablaSplit[34].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en la tabla de medicos";
                return message;

            }
            if (tablaSplit[35].ToString().Trim() == "")
            {
                message = "Falta ingresar el código del control a realizar";
                return message;

            }
            if (ValidandoTablas("T_MAE_TIPO_CONTROL_MEDICO", "ID_TIPO_CONTROL_MEDICO", tablaSplit[35].ToString().Trim()) == false)
            {
                message = "El código ingresado no está registrado en los controles pendientes";
                return message;

            }
            if (tablaSplit[36].ToString().Trim() == "")
            {
                message = "Falta ingresar la fecha de vencimiento";
                return message;
            }

            /**** Validando que el medico evaluador este en el rango de fechas correcto *******/

            if (ValidandoFechaMedEval(tablaSplit[34].ToString().Trim(), tablaSplit[26].ToString().Trim()) == 0)
            {
                message = "La Fecha de Evaluación se encuentra fuera del periodo de vigencia del Medico Evaluador";
                return message;
            }

            /**** Validando que la evaluación ingresada no se encuentre asociada a una licencia *******/
            if (ValidandoAsociaLicenciaExiste(DataUtil.ObjectToInt32(tablaSplit[16].ToString().Trim()), DataUtil.ObjectToInt32(tablaSplit[17].ToString().Trim())) > 0)
            {
                message = "La Evaluación ya se encuentra asociada a una licencia en la DGAC";
                //return message;
            }
            return message;
            //return message;
            //return message.TrimStart('|');
        }


        [UserSystem]
        public bool ValidandoTablas(string NOMBRE_TABLA, string NOMBRE_CAMPO, string VALOR)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_CENTRO_MEDICO_AUTORIZADO_LN().prd_validando_tablas(NOMBRE_TABLA, NOMBRE_CAMPO, VALOR);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public int ValidandoFechaMedEval(string XIDMEDICOEVAL, string FECHAMEDEVAL)
        {
            int flag = 0;
            string message;

            try
            {
                flag = new T_GENM_CENTRO_MEDICO_AUTORIZADO_LN().prd_valida_fech_medico(XIDMEDICOEVAL, FECHAMEDEVAL);
            }
            catch (Exception ex)
            {
                flag = 0;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public int ValidandoAsociaLicenciaExiste(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO)
        {
            int flag = 0;
            string message;

            try
            {
                flag = new T_GENM_CENTRO_MEDICO_AUTORIZADO_LN().prd_asoc_licencia_existe(EVAL_NRO_FICHA, ID_LOCAL_MEDICO);
            }
            catch (Exception ex)
            {
                flag = 0;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public bool ValidandoEvaluacionExiste(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string PAC_ALEACTORIO)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_CENTRO_MEDICO_AUTORIZADO_LN().prd_valida_eval_existe(EVAL_NRO_FICHA, ID_LOCAL_MEDICO, FLG_EVALUACION, PAC_ALEACTORIO);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public bool ValidandoEvaluacionExisteOne(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string PAC_ALEACTORIO)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_CENTRO_MEDICO_AUTORIZADO_LN().prd_valida_eval_existe_one(EVAL_NRO_FICHA, ID_LOCAL_MEDICO, FLG_EVALUACION, PAC_ALEACTORIO);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public bool ValidandoExamenExiste(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string COD_EXAM, string PAC_ALEACTORIO)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_CENTRO_MEDICO_AUTORIZADO_LN().prd_valida_examen_existe(EVAL_NRO_FICHA, ID_LOCAL_MEDICO, FLG_EVALUACION, COD_EXAM, PAC_ALEACTORIO);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}

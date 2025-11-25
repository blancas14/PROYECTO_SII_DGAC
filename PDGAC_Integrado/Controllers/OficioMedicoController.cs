using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Novacode;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class OficioMedicoController : baseController
    {
        string logo = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";
        string Link = "https://siidgac.mtc.gob.pe";

        [UserSystem]
        public ActionResult Index(string Index)
        {
             
            var Id_DirectorDSA = ConfigurationManager.AppSettings["IdDirectorDSA"];

            T_GENM_OFICIO_MEDICO o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_MEDICO();
            o_GENM_OFICIO_INSPECCION.XID_INSPECCION_MEDICO = Index;
            o_GENM_OFICIO_INSPECCION.o_T_GENM_INSPECCION_MEDICO = new T_GENM_INSPECCION_MEDICO_LN().prd_detalle_inspeccion(Index);
            
            ViewBag.ListaAcronimo = new T_MAE_ACRONIMO_LN().prd_select_acronimo();
            ViewBag.ListaContacto = new T_GENM_CONTACTO_LN().prd_select_contacto_cargo(o_GENM_OFICIO_INSPECCION.o_T_GENM_INSPECCION_MEDICO.XID_PERSONA_JURIDICA);
            ViewBag.ListaFirmaOficio = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_firma_ds(o_GENM_OFICIO_INSPECCION.o_T_GENM_INSPECCION_MEDICO.XID_COORDINACION_TECNICA, Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR), DataUtil.ObjectToIntTryParse(Id_DirectorDSA));
            ViewBag.ListaCargoFirma = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_cargo_firma_ds(o_GENM_OFICIO_INSPECCION.o_T_GENM_INSPECCION_MEDICO.XID_COORDINACION_TECNICA, (int)EnumCargoTrabajador.Id_Cargo_DirectorDSA, (int)EnumCargoTrabajador.Id_Cargo_DirectorAvsec, (int)EnumCargoTrabajador.Id_Inspector, (int)EnumCargoTrabajador.Id_Cargo_IPM, (int)EnumCargoTrabajador.Id_Cargo_IPO, (int)EnumCargoTrabajador.Id_Cargo_CT_AVSEC);

            string Fecha_Inspeccion = o_GENM_OFICIO_INSPECCION.o_T_GENM_INSPECCION_MEDICO.FECHA_INSP.Day.ToString() + " de " + o_GENM_OFICIO_INSPECCION.o_T_GENM_INSPECCION_MEDICO.FECHA_INSP.ToString("MMMM") + " del " + o_GENM_OFICIO_INSPECCION.o_T_GENM_INSPECCION_MEDICO.FECHA_INSP.Year.ToString();

            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            string direccion_oficio = new T_GENM_OFICIO_INSPECCION_LN().prd_oficio_direccion(o_GENM_OFICIO_INSPECCION.o_T_GENM_INSPECCION_MEDICO.XID_PERSONA_JURIDICA);

            
            o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "OFICIO";
            o_GENM_OFICIO_INSPECCION.XID_OFICIO_MEDICO = o_GENM_OFICIO_INSPECCION.XID_OFICIO_MEDICO;
            o_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-MTC/12.04";
            o_GENM_OFICIO_INSPECCION.DIRECCION_OFICIO = direccion_oficio;
            o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = Fecha_Inspeccion;
            o_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
                
            o_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
            o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se realizó una Inspección de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
            o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto; su representada en un plazo no mayor a 10 días después de recibido el presente documento, deberá presentar a la DSA el levantamiento de la discrepancia, asimismo ";
            o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "deberá informar sobre las acciones preventivas que su representada ha tomado en relación a las discrepancias encontrada.";
                
            o_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_GENM_OFICIO_INSPECCION.l_Numero_Oficio = new T_GENM_OFICIO_MEDICO_LN().prd_lista_oficio(Index);

            
            return PartialView("Index", o_GENM_OFICIO_INSPECCION);

            //LlenarCombos();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveOficio(T_GENM_OFICIO_MEDICO Oficios, List<T_GENM_OFICIO_MED_REFE> ListOficios)
        {
            Oficios.FEC_ACT = DateTime.Now;
            Oficios.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();

            string Id_Oficio_Inspeccion = "";
            //string Oficio_Inspeccion = "";
            //string Num_Oficio_Insp = "";

            /*Generar Oficio*/
            string Id_Tipo_Reporte = "";
            //bool flag = true;
            string error_mensaje = "";
            string message = "";
            /**/

            try
            {
                
                
                Oficios.FEC_REG = Variables.FechaHoy;
                Oficios.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Oficios.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Oficios.FEC_ACT = Variables.FechaHoy;
                Oficios.FLG_ESTADO = true;
                

                //Oficio Reiterativo
                List<T_GENM_OFICIO_MED_REFE> l_Referencia_Oficio = new List<T_GENM_OFICIO_MED_REFE>();
                if (ListOficios != null)
                {
                    foreach (T_GENM_OFICIO_MED_REFE obj_referencia_oficio in ListOficios)
                    {
                        T_GENM_OFICIO_MED_REFE o_referencia_oficio = new T_GENM_OFICIO_MED_REFE();
                        o_referencia_oficio.ID_OFICIO_REFERENCIA = Convert.ToInt32(obj_referencia_oficio.ID_OFICIO_REFERENCIA);                        
                        l_Referencia_Oficio.Add(o_referencia_oficio);
                    }
                }

                var xReferenciaOficio = new XElement("ROW",
                            from emp in l_Referencia_Oficio
                            select new XElement("T_GENM_OFICIO_MED_REFE",
                                           new XElement("ID_OFICIO_REFERENCIA", emp.ID_OFICIO_REFERENCIA)
                                       ));

                
                
                if (DataUtil.NullString(Oficios.XID_OFICIO_MEDICO).Trim().Equals(string.Empty))
                {
                    //Inserta Oficio
                    
                    result = new T_GENM_OFICIO_MEDICO_LN().prd_inserta_oficio_medico(Oficios, xReferenciaOficio);
                    

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        //Id_Oficio_Inspeccion = Convert.ToString(result["Id_Oficio_Inspeccion"]);
                        Id_Oficio_Inspeccion = CShrapEncryption.EncryptString(result["Id_Oficio_Medico"].ToString().Trim(), VariablesWeb.AuthKey);
                        //Num_Oficio_Insp = Oficios.NUMERO_OFICIO.ToString();
                    }


                }
                else
                {
                    //Actualiza Oficio
                    result = new T_GENM_OFICIO_MEDICO_LN().prd_actualiza_oficio_medico(Oficios, xReferenciaOficio);
                    


                    Id_Oficio_Inspeccion = Oficios.XID_OFICIO_MEDICO;
                    //Num_Oficio_Insp = Oficios.NUMERO_OFICIO.ToString();

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                }

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    
                    Id_Tipo_Reporte = "1,2";

                    foreach (string objTipoReporte in Id_Tipo_Reporte.Split(','))
                    {
                        if (SaveWordOficio(Id_Oficio_Inspeccion, Convert.ToInt32(objTipoReporte), out message))
                        {
                            error_mensaje = "Exito al generar el Ofico";
                        }
                        else
                        {
                            error_mensaje = "Se genero el Oficio sin el Word " + message;
                            lista.Add("*", error_mensaje);
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);

                        }

                    }
                    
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
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarVerOficios(string objInspeccion, int page = 0, int pageSize = 10)
        {

            List<T_GENM_OFICIO_MEDICO> l_T_GENM_VER_OFICIOS = new List<T_GENM_OFICIO_MEDICO>();

            if (!objInspeccion.Trim().Equals(string.Empty))
            {
                l_T_GENM_VER_OFICIOS = new T_GENM_OFICIO_MEDICO_LN().prd_sel_pag_ver_oficios(objInspeccion, page, pageSize);
            }
            
            pageSize = l_T_GENM_VER_OFICIOS.Count == 0 ? 0 : l_T_GENM_VER_OFICIOS[0].TotalVirtual;
            return Json(new { l_T_GENM_VER_OFICIOS = l_T_GENM_VER_OFICIOS, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult EditarOficio(string Index, string Id_Inspeccion)
        {
            T_GENM_OFICIO_MEDICO Oficio_Inspeccion = new T_GENM_OFICIO_MEDICO();
            Oficio_Inspeccion.XID_OFICIO_MEDICO = Index;
            Oficio_Inspeccion.XID_INSPECCION_MEDICO = Id_Inspeccion;

            Oficio_Inspeccion = new T_GENM_OFICIO_MEDICO_LN().prd_detalle_oficio_inspec(Oficio_Inspeccion);

            return Json(new { rpta = true, l_Oficio = Oficio_Inspeccion }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ValidarOficio(string Index = "", string Inspeccion = "")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string Id_Tipo_Reporte = "";
            string message = "";
            string error_mensaje = "";
            
            try
            {
                T_GENM_OFICIO_MEDICO o_Oficio_Inspeccion = new T_GENM_OFICIO_MEDICO();
                o_Oficio_Inspeccion.XID_OFICIO_MEDICO = Index;
                

                result = new T_GENM_OFICIO_MEDICO_LN().prd_update_flg_oficio(o_Oficio_Inspeccion);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Id_Tipo_Reporte = "1,2";

                    foreach (string objTipoReporte in Id_Tipo_Reporte.Split(','))
                    {
                        if (SaveWordOficio(Index, Convert.ToInt32(objTipoReporte), out message))
                        {
                            error_mensaje = "Exito al generar el Ofico";
                        }
                        else
                        {
                            error_mensaje = "Se genero el Oficio sin el Word " + message;
                            lista.Add("*", error_mensaje);
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);

                        }

                    }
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
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public bool SaveWordOficio(string Id_Oficio_Inspeccion, int TIPO_REPORTE, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";
                
                carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosMedico"];

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_MEDICO oficio_inspeccion = new T_GENM_OFICIO_MEDICO_LN().prd_rpt_oficio_medico(Id_Oficio_Inspeccion);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));



                    DataTable datatable = new DataTable();

                    datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Sustento"), new DataColumn("Detalle"), new DataColumn("Fecha"), new DataColumn("Flag") });

                    datatable.Rows.Add
                    (
                        "N°",
                        "SUSTENTO",
                        "DISCREPANCIA",
                        "FECHA VENCIMIENTO",
                        "1"
                    );

                    foreach (var objDiscrepancia in oficio_inspeccion.l_T_GENM_DISCREPANCIA_MEDICO)
                    {
                        int splitcant = 0;
                        foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                        {
                            splitcant = splitcant + 1;
                            if (splitcant == 1)
                            {
                                datatable.Rows.Add
                                (
                                    objDiscrepancia.NUM_ORDEN,
                                    objDiscrepancia.DOCUMENTO_SUSTENTO,
                                    obj,
                                    objDiscrepancia.XFECHA_VENCIMIENTO,
                                    "1"
                                );
                            }
                            else
                            {
                                datatable.Rows.Add
                                (
                                    "",
                                    "",
                                    obj,
                                    "",
                                    "0"
                                );
                            }


                        }
                        /*
                        datatable.Rows.Add
                        (
                            objDiscrepancia.NUM_ORDEN,
                            objDiscrepancia.DOCUMENTO_SUSTENTO,
                            objDiscrepancia.OBSERVACION_DISC,
                            objDiscrepancia.XFECHA_VENCIMIENTO

                        );*/
                    }

                    Table t = document.Tables[0];

                    Border b = new Border(BorderStyle.Tcbs_single, BorderSize.one, 0, Color.Black);

                    Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count - 1);

                    table.Design = t.Design;

                    table.AutoFit = AutoFit.ColumnWidth;

                    table.SetColumnWidth(0, 567.0);
                    table.SetColumnWidth(1, 1387);
                    table.SetColumnWidth(2, 5571);
                    table.SetColumnWidth(3, 1377);

                    for (int row = 0; row < table.RowCount; row++)
                    {
                        for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                        {
                            bool flg = Convert.ToBoolean(Convert.ToInt16(datatable.Rows[row].ItemArray[4].ToString()));

                            if (cell == 0)
                            {
                                table.Rows[row].Cells[cell].Width = 37.8;
                                table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                            }
                            else if (cell == 1)
                            {
                                table.Rows[row].Cells[cell].Width = 92.47;
                                table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                            }
                            else if (cell == 2)
                            {
                                table.Rows[row].Cells[cell].Width = 371.4;
                                table.Rows[row].Paragraphs[2].Alignment = Alignment.both;
                            }
                            else
                            {
                                table.Rows[row].Cells[cell].Width = 91.8;
                                table.Rows[row].Paragraphs[3].Alignment = Alignment.both;
                            }

                            table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                            if (flg)
                            {
                                //table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Left, b);
                                table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Top, b);
                            }

                            table.Rows[0].Paragraphs[cell].Alignment = Alignment.center;
                        }



                    }
                    /*
                    table.MergeCellsInColumn(0, 0, 2);
                    table.MergeCellsInColumn(1, 0, 2);
                    table.MergeCellsInColumn(2, 0, 2);
                    */

                    table.SetBorder(TableBorderType.InsideV, b);
                    table.SetBorder(TableBorderType.Top, b);
                    table.SetBorder(TableBorderType.Bottom, b);
                    table.SetBorder(TableBorderType.Right, b);
                    table.SetBorder(TableBorderType.Left, b);

                    t.Remove();

                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));

                        if (oficio_inspeccion.ID_CARGO_OFICIO == (int)EnumCargoTrabajador.Id_Cargo_IPO)
                        {
                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("OPS").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }
                        else
                        {
                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("OPS").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }

                        document.AddCustomProperty(new CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
                        document.AddCustomProperty(new CustomProperty("_DES_CARGO_INS_FIRMA", oficio_inspeccion.DES_CARG_INSPEC));
                        document.AddCustomProperty(new CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new CustomProperty("_DES_CARGO_INS_FIRMA", ""));
                        document.AddCustomProperty(new CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;                    
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                    //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.


                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.ID_OFICIO_MEDICO + name_reporte));


                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystemAttribute]
        public ActionResult DescargarOficio(string Index = "", int Id_Tipo_Reporte = 0)
        {
            string carpeta = "";
            string cod_oficio = "";
            string Ruta_Documento = "";

            cod_oficio = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);

            carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosMedico"];

            string carpeta_coord = carpeta;
            string type = "docx";
            string ContentType = GetMimeType(type);
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];


            string name_reporte = "";

            if (Id_Tipo_Reporte == 1)
            {
                name_reporte = "_ARCHIVO";
            }
            else
            {
                name_reporte = "_OPERADOR";
            }

            string anio_pv = "";
            int tam_var = 0;
            string anio = "";
            string Ruta_Documento_Carga_Oficio = "";

            T_GENM_OFICIO_MEDICO oficio_inspeccion = new T_GENM_OFICIO_MEDICO();

            oficio_inspeccion = new T_GENM_OFICIO_MEDICO_LN().prd_rpt_oficio_medico(Index);

            anio_pv = oficio_inspeccion.XFECHA_OFICIO;
            tam_var = anio_pv.Length;
            anio = anio_pv.Substring((tam_var - 4), 4);

            Ruta_Documento_Carga_Oficio = @"\\" + server
                        + @"\" + carpeta_coord + @"\" + anio;

            Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\"
                        + oficio_inspeccion.ID_OFICIO_MEDICO
                        + name_reporte
                        + "." + type;




            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = oficio_inspeccion.REFERENCIA_5 + name_reporte, Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + cd.FileName.ToString() + ".docx");

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

    }
}


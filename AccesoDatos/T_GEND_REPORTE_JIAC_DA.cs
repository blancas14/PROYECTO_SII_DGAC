using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_REPORTE_JIAC_DA : BaseConexion
    {
        public T_GEND_REPORTE_JIAC prd_Get_Report_Detail1(string id_tipo_infractor, string id_infractor, string cat_infraccion, string flg_aprobado, string fec_hecho_ini, string fec_hecho_fin, string Id_Tram_Mesa, string num_Docu, string I_Ano_Mesa, string num_Exp, string I_Ano_Exp)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORT_JUNTA_INFRACCIONES.prd_sel_pag_Infracciones", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    //tipo de infractor
                    int id_Tipo_infractor;
                    if (id_tipo_infractor.ToString().Trim().Equals("")) { id_Tipo_infractor = 0; }
                    else { id_Tipo_infractor = Convert.ToInt32(CShrapEncryption.DecryptString(id_tipo_infractor.Trim(), VariablesWeb.AuthKey)); }


                    //tipo de tramite mesa de partes
                    int Id_Tramite_Mesa;
                    if (Id_Tram_Mesa.ToString().Trim().Equals("")) { Id_Tramite_Mesa = 0; }
                    else { Id_Tramite_Mesa = Convert.ToInt32( CShrapEncryption.DecryptString(Id_Tram_Mesa.ToString().Trim(), VariablesWeb.AuthKey)); }

                    //Año del Tramite de Mesa de Partes
                    int Id_anio_Mesa;
                    if (I_Ano_Mesa.ToString().Trim().Equals("")) { Id_anio_Mesa = 0; }
                    else { Id_anio_Mesa = Convert.ToInt32(CShrapEncryption.DecryptString(I_Ano_Mesa.ToString().Trim(), VariablesWeb.AuthKey)); }

                    //Año del Expediente
                    int Id_anio_Exped;
                    if (I_Ano_Exp.ToString().Trim().Equals("")) { Id_anio_Exped = 0; }
                    else { Id_anio_Exped = Convert.ToInt32(CShrapEncryption.DecryptString(I_Ano_Exp.ToString().Trim(), VariablesWeb.AuthKey)); }

                    cmd.Parameters.Add("In_Id_Tipo_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = id_Tipo_infractor;
                    cmd.Parameters.Add("In_Id_Infractor", OracleDbType.Varchar2, ParameterDirection.Input).Value = id_infractor.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Varchar2, ParameterDirection.Input).Value = cat_infraccion.ToString().Trim();
                    cmd.Parameters.Add("In_flg_Aprobado", OracleDbType.Char, ParameterDirection.Input).Value = flg_aprobado.Trim();
                    cmd.Parameters.Add("str_fec_ini", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fec_hecho_ini.Trim()).Date;
                    cmd.Parameters.Add("str_fec_fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fec_hecho_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Tram_Mesa", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tramite_Mesa;
                    cmd.Parameters.Add("In_Num_Docu", OracleDbType.Varchar2, ParameterDirection.Input).Value = num_Docu.ToString().Trim();
                    cmd.Parameters.Add("In_Ano_Mesa", OracleDbType.Int32, ParameterDirection.Input).Value = Id_anio_Mesa;
                    cmd.Parameters.Add("In_Num_Exp", OracleDbType.Varchar2, ParameterDirection.Input).Value = num_Exp.ToString().Trim();
                    cmd.Parameters.Add("In_Ano_Exp", OracleDbType.Int32, ParameterDirection.Input).Value = Id_anio_Exped;
                    cmd.Parameters.Add("Out_Cur_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Disposicion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pagos_Coactivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_REPORTE_JIAC T_Gend_Reporte_Jiac = new T_GEND_REPORTE_JIAC();

                    List<T_GENM_INFRACCION> l_TGenm_Infraccion = new List<T_GENM_INFRACCION>();

                    foreach(DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFRACCION obj_TGenm_Infraccion = new T_GENM_INFRACCION();
                        obj_TGenm_Infraccion.ID_INFRACCION = Convert.ToInt32(dr["ID_INFRACCION"]);
                        obj_TGenm_Infraccion.NUM_DOC_INI = dr["DOCU_INI"].ToString().Trim();
                        obj_TGenm_Infraccion.NUM_DOC_EXP = dr["DOCU_EXP"].ToString().Trim();                                                                     
                        obj_TGenm_Infraccion.NOM_INFRACTOR = dr["NOM_INFRACTOR"].ToString().Trim();
                        obj_TGenm_Infraccion.CATEGORIA_INFRACTOR = dr["CAT_INFRACTOR"].ToString().Trim();
                        obj_TGenm_Infraccion.DESCRIPCION = dr["DESC_INFRACCION"].ToString().Trim();
                        obj_TGenm_Infraccion.LUGAR_INFRACCION = dr["LUGAR_INFRACCION"].ToString().Trim();
                        obj_TGenm_Infraccion.STR_FECHA_HECHO = dr["FEC_HECHO"].ToString();

                        obj_TGenm_Infraccion.AREA_SOLICITANTE = dr["DESC_SOLICITANTE"].ToString();
                        obj_TGenm_Infraccion.NUM_DOCU_INICIO = dr["DOC_ORIGEN_SOME"].ToString();
                        obj_TGenm_Infraccion.STR_FECHA_SOME = dr["FEC_ORIGEN_SOME"].ToString();

                        obj_TGenm_Infraccion.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                        obj_TGenm_Infraccion.OBSERVACION = dr["OBSERVACION"].ToString();
                        obj_TGenm_Infraccion.DESC_ESTADO = dr["DESC_ESTADO"].ToString();
                        obj_TGenm_Infraccion.COLOR = dr["COLOR"].ToString();

                        l_TGenm_Infraccion.Add(obj_TGenm_Infraccion);
                    }

                    List<T_GEND_DISPOSICION_INFRACCION> l_T_Gend_Disposicion_Infrac = new List<T_GEND_DISPOSICION_INFRACCION>();


                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_DISPOSICION_INFRACCION obj_TGend_Disposicion_Infraccion = new T_GEND_DISPOSICION_INFRACCION();

                        obj_TGend_Disposicion_Infraccion.ID_INFRACCION = Convert.ToInt32(dr["ID_INFRACCION"].ToString());
                        obj_TGend_Disposicion_Infraccion.ID_UNIDAD_ORGANICA = Convert.ToInt32(dr["ID_UNIDAD_ORGANICA"].ToString());
                        obj_TGend_Disposicion_Infraccion.ID_UNIDAD_ACCION = Convert.ToInt32(dr["ID_UNIDAD_ACCION"].ToString());
                        obj_TGend_Disposicion_Infraccion.ID_DETALLE_INFRACCION = Convert.ToInt32(dr["ID_DETALLE_INFRACCION"].ToString());
                        obj_TGend_Disposicion_Infraccion.ID_DISPOSICION_INFRACCION = Convert.ToInt32(dr["ID_DISPOSICION_INFRACCION"].ToString());
                        obj_TGend_Disposicion_Infraccion.RPT_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_FEC_EMISION_DIS = dr["FEC_EMISION_DIS"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_FEC_NOTIFICACION_DIS = dr["FEC_NOTIFICACION_DIS"].ToString();

                        obj_TGend_Disposicion_Infraccion.RPT_DOC_TRAMITE_S = dr["NUM_DOC_TRAMITE_S"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_NUM_DOC_NOTI = dr["NUM_DOC_NOTI"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_FEC_EMISION_NOTI = dr["FEC_EMISION_NOTI"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_DESC_SANCION = dr["DESC_SANCION"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_CANTIDAD = dr["CANTIDAD"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_UNIDAD = dr["UNIDAD"].ToString();

                        obj_TGend_Disposicion_Infraccion.RPT_NUM_DOC_REC = dr["NUM_DOC_REC"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_DESC_RESULTADO = dr["DESC_RESULTADO"].ToString();

                        obj_TGend_Disposicion_Infraccion.RPT_DESC_PAGO = dr["DESC_TPAGO"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_MONTO_PAGO = dr["MONTO_PAGO"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_NRO_RECIBO = dr["NRO_RECIBO"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_FEC_PAGO = dr["FEC_PAGO"].ToString();

                        obj_TGend_Disposicion_Infraccion.RPT_DESC_EXPEDIENTE = dr["DESC_EXPEDIENTE"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_OBS_RESULTADO = dr["OBS_RESULTADO"].ToString();

                        l_T_Gend_Disposicion_Infrac.Add(obj_TGend_Disposicion_Infraccion);
                    }


                    List<T_GEND_PAGOS_INFRACCION> l_TGend_Pagos_Coactivo = new List<T_GEND_PAGOS_INFRACCION>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_PAGOS_INFRACCION obj_T_GEND_PAGOS_INFRACCION = new T_GEND_PAGOS_INFRACCION();
                        obj_T_GEND_PAGOS_INFRACCION.ID_INFRACCION = Convert.ToInt32(dr["ID_INFRACCION"].ToString());
                        obj_T_GEND_PAGOS_INFRACCION.RPT_DOC_TRAMITE = dr["DOC_PAGO"].ToString();
                        obj_T_GEND_PAGOS_INFRACCION.RPT_MONTO = dr["MONTO"].ToString();
                        obj_T_GEND_PAGOS_INFRACCION.RPT_RECIBO = dr["NRO_RECIBO"].ToString();
                        obj_T_GEND_PAGOS_INFRACCION.STRFEC_PAGO = dr["FEC_PAGO"].ToString();
                        l_TGend_Pagos_Coactivo.Add(obj_T_GEND_PAGOS_INFRACCION);
                    }


                    T_Gend_Reporte_Jiac.l_T_Genm_Infraccion = l_TGenm_Infraccion;
                    T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac = l_T_Gend_Disposicion_Infrac;
                    T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo = l_TGend_Pagos_Coactivo;

                    cn.Close();
                    return T_Gend_Reporte_Jiac;
                }
            }
        }


        public T_GEND_REPORTE_JIAC prd_Get_Report_Situacion(string id_Unidad_Organica, string id_Unidad_Accion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORT_JUNTA_INFRACCIONES.prd_select_Last_Action", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();


                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(id_Unidad_Organica.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(id_Unidad_Accion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Disposicion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pagos_Coactivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_REPORTE_JIAC T_Gend_Reporte_Jiac = new T_GEND_REPORTE_JIAC();

                    List<T_GENM_INFRACCION> l_TGenm_Infraccion = new List<T_GENM_INFRACCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFRACCION obj_TGenm_Infraccion = new T_GENM_INFRACCION();
                        obj_TGenm_Infraccion.ID_INFRACCION = Convert.ToInt32(dr["ID_INFRACCION"]);
                        obj_TGenm_Infraccion.NUM_DOC_INI = dr["DOCU_INI"].ToString().Trim();
                        obj_TGenm_Infraccion.NUM_DOC_EXP = dr["DOCU_EXP"].ToString().Trim();
                        obj_TGenm_Infraccion.NOM_INFRACTOR = dr["NOM_INFRACTOR"].ToString().Trim();
                        obj_TGenm_Infraccion.CATEGORIA_INFRACTOR = dr["CAT_INFRACTOR"].ToString().Trim();
                        obj_TGenm_Infraccion.DESCRIPCION = dr["DESC_INFRACCION"].ToString().Trim();
                        obj_TGenm_Infraccion.LUGAR_INFRACCION = dr["LUGAR_INFRACCION"].ToString().Trim();
                        obj_TGenm_Infraccion.STR_FECHA_HECHO = dr["FEC_HECHO"].ToString();

                        obj_TGenm_Infraccion.AREA_SOLICITANTE = dr["DESC_SOLICITANTE"].ToString();
                        obj_TGenm_Infraccion.NUM_DOCU_INICIO = dr["DOC_ORIGEN_SOME"].ToString();
                        obj_TGenm_Infraccion.STR_FECHA_SOME = dr["FEC_ORIGEN_SOME"].ToString();

                        obj_TGenm_Infraccion.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGenm_Infraccion.DESC_ESTADO = dr["DESC_ESTADO"].ToString();
                        obj_TGenm_Infraccion.COLOR = dr["COLOR"].ToString();
                        obj_TGenm_Infraccion.OBSERVACION = dr["OBSERVACION"].ToString();


                        l_TGenm_Infraccion.Add(obj_TGenm_Infraccion);
                    }

                    List<T_GEND_DISPOSICION_INFRACCION> l_T_Gend_Disposicion_Infrac = new List<T_GEND_DISPOSICION_INFRACCION>();


                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_DISPOSICION_INFRACCION obj_TGend_Disposicion_Infraccion = new T_GEND_DISPOSICION_INFRACCION();

                        obj_TGend_Disposicion_Infraccion.ID_INFRACCION = Convert.ToInt32(dr["ID_INFRACCION"].ToString());
                        obj_TGend_Disposicion_Infraccion.ID_UNIDAD_ORGANICA = Convert.ToInt32(dr["ID_UNIDAD_ORGANICA"].ToString());
                        obj_TGend_Disposicion_Infraccion.ID_UNIDAD_ACCION = Convert.ToInt32(dr["ID_UNIDAD_ACCION"].ToString());
                        obj_TGend_Disposicion_Infraccion.ID_DETALLE_INFRACCION = Convert.ToInt32(dr["ID_DETALLE_INFRACCION"].ToString());
                        obj_TGend_Disposicion_Infraccion.ID_DISPOSICION_INFRACCION = Convert.ToInt32(dr["ID_DISPOSICION_INFRACCION"].ToString());
                        obj_TGend_Disposicion_Infraccion.RPT_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_FEC_EMISION_DIS = dr["FEC_EMISION_DIS"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_FEC_NOTIFICACION_DIS = dr["FEC_NOTIFICACION_DIS"].ToString();

                        obj_TGend_Disposicion_Infraccion.RPT_DOC_TRAMITE_S = dr["NUM_DOC_TRAMITE_S"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_NUM_DOC_NOTI = dr["NUM_DOC_NOTI"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_FEC_EMISION_NOTI = dr["FEC_EMISION_NOTI"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_DESC_SANCION = dr["DESC_SANCION"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_CANTIDAD = dr["CANTIDAD"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_UNIDAD = dr["UNIDAD"].ToString();

                        obj_TGend_Disposicion_Infraccion.RPT_NUM_DOC_REC = dr["NUM_DOC_REC"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_DESC_RESULTADO = dr["DESC_RESULTADO"].ToString();

                        obj_TGend_Disposicion_Infraccion.RPT_DESC_PAGO = dr["DESC_TPAGO"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_MONTO_PAGO = dr["MONTO_PAGO"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_NRO_RECIBO = dr["NRO_RECIBO"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_FEC_PAGO = dr["FEC_PAGO"].ToString();

                        obj_TGend_Disposicion_Infraccion.RPT_DESC_EXPEDIENTE = dr["DESC_EXPEDIENTE"].ToString();
                        obj_TGend_Disposicion_Infraccion.RPT_OBS_RESULTADO = dr["OBS_RESULTADO"].ToString();

                        l_T_Gend_Disposicion_Infrac.Add(obj_TGend_Disposicion_Infraccion);
                    }


                    List<T_GEND_PAGOS_INFRACCION> l_TGend_Pagos_Coactivo = new List<T_GEND_PAGOS_INFRACCION>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_PAGOS_INFRACCION obj_T_GEND_PAGOS_INFRACCION = new T_GEND_PAGOS_INFRACCION();
                        obj_T_GEND_PAGOS_INFRACCION.ID_INFRACCION = Convert.ToInt32(dr["ID_INFRACCION"].ToString());
                        obj_T_GEND_PAGOS_INFRACCION.RPT_DOC_TRAMITE = dr["DOC_PAGO"].ToString();
                        obj_T_GEND_PAGOS_INFRACCION.RPT_MONTO = dr["MONTO"].ToString();
                        obj_T_GEND_PAGOS_INFRACCION.RPT_RECIBO = dr["NRO_RECIBO"].ToString();
                        obj_T_GEND_PAGOS_INFRACCION.STRFEC_PAGO = dr["FEC_PAGO"].ToString();
                        l_TGend_Pagos_Coactivo.Add(obj_T_GEND_PAGOS_INFRACCION);
                    }


                    T_Gend_Reporte_Jiac.l_T_Genm_Infraccion = l_TGenm_Infraccion;
                    T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac = l_T_Gend_Disposicion_Infrac;
                    T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo = l_TGend_Pagos_Coactivo;

                    cn.Close();
                    return T_Gend_Reporte_Jiac;
                }
            }
        }


    }
}

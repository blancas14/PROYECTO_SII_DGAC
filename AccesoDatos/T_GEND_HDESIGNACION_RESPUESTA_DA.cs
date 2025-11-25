using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_HDESIGNACION_RESPUESTA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_Inserta_EvaluacionItems(XElement xEleItems, string xid_designacion_reunion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_InsertevaluacionItems", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Designacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_designacion_reunion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_EleItems", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItems.ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GEND_HDESIGNACION_RESPUESTA> prd_sel_pag_ItemRespuesta(string xid_designacion_respuesta)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_select_LastVersion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_designacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_designacion_respuesta.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_LastItems", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_HDESIGNACION_RESPUESTA> l_GEND_HDESIGNACION_RESPUESTA = new List<T_GEND_HDESIGNACION_RESPUESTA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_HDESIGNACION_RESPUESTA o_T_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_AREA_EVALUACION = "0";
                        o_T_GEND_HDESIGNACION_RESPUESTA.DESC_AREA_EVALUACION = dr["DESC_AREA"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_ITEM_GIRO_AREA = CShrapEncryption.EncryptString(dr["ID_ITEM_GIRO_AREA"].ToString().Trim(),VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.DESC_ITEM_EVALUACION = dr["DESC_ITEM"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.STR_NUM_DOC_TRAMITE = dr["STR_NUM_DOC_TRAMITE"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.NUM_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.STR_FEC_OFICIO = dr["FEC_OFICIO"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.RESUMEN_RESPUESTA = dr["RESUMEN_RESPUESTA"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.FLG_PRESENTO = dr["FLG_PRESENTO"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XFLG_PRESENTO = dr["XFLG_PRESENTO"].ToString().Trim();
                        l_GEND_HDESIGNACION_RESPUESTA.Add(o_T_GEND_HDESIGNACION_RESPUESTA);
                    }

                    cn.Close();
                    return l_GEND_HDESIGNACION_RESPUESTA;
                }
            }
        }

        public T_GEND_HDESIGNACION_RESPUESTA prd_Cab_HDesignacion (string xid_designacion_reunion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Cabecera_Hdesignacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Designacion_Reunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_designacion_reunion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Designacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pasos_Designacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_HDESIGNACION_RESPUESTA obj_TGEND_HDESIGNACION_RESPUESTA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA();
                        obj_TGEND_HDESIGNACION_RESPUESTA.XID_DESIGNACION_REUNION = CShrapEncryption.EncryptString(dr["ID_DESIGNACION_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_HDESIGNACION_RESPUESTA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGEND_HDESIGNACION_RESPUESTA.RUC = dr["RUC"].ToString().Trim();
                        obj_TGEND_HDESIGNACION_RESPUESTA.DESC_PROCESO = dr["DESC_GIRO"].ToString().Trim() + "  /  "+dr["STR_RAP"].ToString().Trim();
                        obj_TGEND_HDESIGNACION_RESPUESTA.ORDEN_FASE = dr["ORDEN_FASE"].ToString().Trim();
                    }

                    List<BEAutocomplete> l_Versiones = new List<BEAutocomplete>();
                    BEAutocomplete o_Versiones = null;

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        o_Versiones = new BEAutocomplete();
                        o_Versiones.label = "VERSIÓN " + dr["PASO"].ToString().Trim();
                        o_Versiones.value = dr["PASO"].ToString().Trim();
                        l_Versiones.Add(o_Versiones);
                    }

                    cn.Close();

                    obj_TGEND_HDESIGNACION_RESPUESTA.l_Autocomplete = l_Versiones;

                    return obj_TGEND_HDESIGNACION_RESPUESTA;
                }
            }
        }


        public List<T_GEND_HDESIGNACION_RESPUESTA> prd_sel_pag_HItemRespuesta(string xid_designacion_respuesta, string xpaso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_select_HVersion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_designacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_designacion_respuesta.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Paso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(xpaso.Trim());
                    cmd.Parameters.Add("Out_Cur_HItems", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_HDESIGNACION_RESPUESTA> l_GEND_HDESIGNACION_RESPUESTA = new List<T_GEND_HDESIGNACION_RESPUESTA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_HDESIGNACION_RESPUESTA o_T_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_AREA_EVALUACION = "0";
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_HDESIGNACION_RESPUESTA = CShrapEncryption.EncryptString(dr["ID_HDESIGNACION_RESPUESTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.DESC_AREA_EVALUACION = dr["DESC_AREA"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_ITEM_GIRO_AREA = CShrapEncryption.EncryptString(dr["ID_ITEM_GIRO_AREA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.DESC_ITEM_EVALUACION = dr["DESC_ITEM"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.STR_NUM_DOC_TRAMITE = dr["STR_NUM_DOC_TRAMITE"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.NUM_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.STR_FEC_OFICIO = dr["FEC_OFICIO"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.RESUMEN_RESPUESTA = dr["RESUMEN_RESPUESTA"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.FLG_PRESENTO = dr["FLG_PRESENTO"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XFLG_PRESENTO = dr["XFLG_PRESENTO"].ToString().Trim();
                        l_GEND_HDESIGNACION_RESPUESTA.Add(o_T_GEND_HDESIGNACION_RESPUESTA);
                    }

                    cn.Close();
                    return l_GEND_HDESIGNACION_RESPUESTA;
                }
            }
        }

        public T_GEND_HDESIGNACION_RESPUESTA prd_Cab_HDesignacionXReunion(string xid_certif_reuniones)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Cabecera_HdesigXreunion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CertificacionReunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_certif_reuniones.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Pasos_Designacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_HDESIGNACION_RESPUESTA obj_TGEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA();

                    List<BEAutocomplete> l_Versiones = new List<BEAutocomplete>();
                    BEAutocomplete o_Versiones = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Versiones = new BEAutocomplete();
                        o_Versiones.label = "VERSIÓN " + dr["PASO"].ToString().Trim();
                        o_Versiones.value = dr["PASO"].ToString().Trim();
                        l_Versiones.Add(o_Versiones);
                    }

                    cn.Close();

                    obj_TGEND_HDESIGNACION_RESPUESTA.l_Autocomplete = l_Versiones;

                    return obj_TGEND_HDESIGNACION_RESPUESTA;
                }
            }
        }


        public List<T_GEND_HDESIGNACION_RESPUESTA> prd_sel_pag_HItemRespuesta2(string xid_certif_reuniones, string xpaso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_select_HVersion_Proc", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CertifReunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_certif_reuniones.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Paso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(xpaso.Trim());
                    cmd.Parameters.Add("Out_Cur_HItems", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_HDESIGNACION_RESPUESTA> l_GEND_HDESIGNACION_RESPUESTA = new List<T_GEND_HDESIGNACION_RESPUESTA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_HDESIGNACION_RESPUESTA o_T_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_AREA_EVALUACION = "0";
                        o_T_GEND_HDESIGNACION_RESPUESTA.DESC_AREA_EVALUACION = dr["DESC_AREA"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_ITEM_GIRO_AREA = CShrapEncryption.EncryptString(dr["ID_ITEM_GIRO_AREA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.DESC_ITEM_EVALUACION = dr["DESC_ITEM"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.STR_NUM_DOC_TRAMITE = dr["STR_NUM_DOC_TRAMITE"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.NUM_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_HDESIGNACION_RESPUESTA.STR_FEC_OFICIO = dr["FEC_OFICIO"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.RESUMEN_RESPUESTA = dr["RESUMEN_RESPUESTA"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.FLG_PRESENTO = dr["FLG_PRESENTO"].ToString().Trim();
                        o_T_GEND_HDESIGNACION_RESPUESTA.XFLG_PRESENTO = dr["XFLG_PRESENTO"].ToString().Trim();
                        l_GEND_HDESIGNACION_RESPUESTA.Add(o_T_GEND_HDESIGNACION_RESPUESTA);
                    }

                    cn.Close();
                    return l_GEND_HDESIGNACION_RESPUESTA;
                }
            }
        }

        public T_GEND_HDESIGNACION_RESPUESTA prd_Get_IdDesignacionReunion(string xid_certif_reuniones)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_GET_ID_DESIGNACION_REUNION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_certif_reuniones", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_certif_reuniones.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Id_DR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_HDESIGNACION_RESPUESTA obj_TGEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_HDESIGNACION_RESPUESTA.XID_DESIGNACION_REUNION = CShrapEncryption.EncryptString(dr["ID_DESIGNACION_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    cn.Close();

                    return obj_TGEND_HDESIGNACION_RESPUESTA;
                }
            }
        }


    }
}

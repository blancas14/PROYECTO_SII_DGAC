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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;


namespace AccesoDatos
{
    public class T_GEND_DETALLE_INFRACCION_DA : BaseConexion
    {
        

        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_INFRACCION> prd_sel_pag_Det_Infra(string In_Id_TipoInfractor, string In_Id_Infractor, string In_Id_Categoria, string flg_aprobado, string str_fec_ini, string str_fec_fin, string str_num_doc_tramite, string str_num_doc_expe, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_Det_Infra", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    int id_tipo_infractor;
                    if (In_Id_TipoInfractor.ToString().Trim().Equals("")) { id_tipo_infractor = 0; }
                    else { id_tipo_infractor = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_TipoInfractor.Trim(), VariablesWeb.AuthKey)); }

                    if (DataUtil.ObjectToString(str_num_doc_expe).Trim().Length==0)
                    {
                        str_num_doc_expe = "0";
                    }

                    cmd.Parameters.Add("In_Id_Tipo_Infractor", OracleDbType.Int32, ParameterDirection.Input).Value = id_tipo_infractor;
                    cmd.Parameters.Add("In_flg_Aprobado", OracleDbType.Char, ParameterDirection.Input).Value = flg_aprobado.Trim();
                    cmd.Parameters.Add("In_Id_Infractor", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Infractor.Trim();
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Categoria.Trim();
                    cmd.Parameters.Add("str_fec_ini", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("str_fec_fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;

                    cmd.Parameters.Add("str_num_doc_tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_num_doc_tramite==null ?"" : str_num_doc_tramite.Trim();
                    cmd.Parameters.Add("str_num_doc_exp", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_num_doc_expe;

                    cmd.Parameters.Add("Out_Cur_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFRACCION> l_GENM_INFRACCION = new List<T_GENM_INFRACCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFRACCION o_GENM_INFRACCION = new T_GENM_INFRACCION();
                        o_GENM_INFRACCION.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_INFRACCION.DESC_DOC_TRAMITE = dr["DOCU"].ToString().Trim();
                        o_GENM_INFRACCION.DESC_T_INFRACCION = dr["T_INFRAC"].ToString().Trim();
                        o_GENM_INFRACCION.NOMBRE_INFRACTOR = dr["NOM_INFRACTOR"].ToString().Trim();
                        o_GENM_INFRACCION.STR_FFEC_HECHO = dr["FEC_HECHO"].ToString();
                        o_GENM_INFRACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_INFRACCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[11].Value.ToString().Trim());
                        l_GENM_INFRACCION.Add(o_GENM_INFRACCION);
                    }

                    cn.Close();
                    return l_GENM_INFRACCION;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_accion(T_GEND_DETALLE_INFRACCION o_T_GEND_DETALLE_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_paso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_UNIDAD_ACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_TipoDocTramite", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE==null ? "0" : CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Num_Doc_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.NUM_DOCU==null?"":o_T_GEND_DETALLE_INFRACCION.NUM_DOCU.ToString();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.XANO==null ?"0":CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Segment_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC==null ?"":o_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC;
                    cmd.Parameters.Add("In_Fec_Emision", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_EMISION;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.OBSERVACION==null ? "" : o_T_GEND_DETALLE_INFRACCION.OBSERVACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_DETALLE_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GEND_DETALLE_INFRACCION> prd_ruta_expediente(string xid_infraccion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_ruta_expediente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_infraccion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_DETALLE_INFRACCION> l_GEND_DETALLE_INFRACCION = new List<T_GEND_DETALLE_INFRACCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_DETALLE_INFRACCION obj_TGEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION();
                        obj_TGEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION = CShrapEncryption.EncryptString(dr["ID_DETALLE_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DETALLE_INFRACCION.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DETALLE_INFRACCION.NUM_PASO = dr["NUM_PASO"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DETALLE_INFRACCION.DESC_RUTA = dr["DESC_RUTA"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.XID_ESTADO_INFRACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DETALLE_INFRACCION.DESC_ESTADO = dr["DESC_ESTADO"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.STR_TRAMITE = dr["STR_TRAMITE"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.STR_FEC_EMISION = dr["FEC_EMISION"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.FLG_ARCHIVAR = dr["FLG_ARCHIVAR"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.FLG_DISPOSICION = dr["FLG_DISPOSICION"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.FLG_COPIADO = dr["FLG_COPIADO"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.FLG_EDITAR_PASO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR_PASO"].ToString().Trim()));
                        obj_TGEND_DETALLE_INFRACCION.DATO_OBSERVACION = dr["DATO_OBSERVACION"].ToString().Trim();
                        obj_TGEND_DETALLE_INFRACCION.TotalVirtual =  Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GEND_DETALLE_INFRACCION.Add(obj_TGEND_DETALLE_INFRACCION);
                    }

                    cn.Close();
                    return l_GEND_DETALLE_INFRACCION;

                }
            }
        }


        public T_GEND_DETALLE_INFRACCION prd_det_paso_Infraccion(T_GEND_DETALLE_INFRACCION o_GEND_DETALLE_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_paso_Infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_DETALLE_INFRACCION.XID_INFRACCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Det_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ruta", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_DETALLE_INFRACCION.XID_UNIDAD_ACCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Detalle_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_DETALLE_INFRACCION obj_T_GEND_DETALLE_INFRACCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION();
                        obj_T_GEND_DETALLE_INFRACCION.ID_INFRACCION = Convert.ToInt32(dr["ID_INFRACCION"].ToString().Trim());
                        obj_T_GEND_DETALLE_INFRACCION.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.ID_DETALLE_INFRACCION = Convert.ToInt32(dr["ID_DETALLE_INFRACCION"].ToString().Trim());
                        obj_T_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION = CShrapEncryption.EncryptString(dr["ID_DETALLE_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.XID_UNIDAD_ACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.NUM_DOCU = dr["NUM_DOC"].ToString().Trim();
                        obj_T_GEND_DETALLE_INFRACCION.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC = dr["SEGMENT_DOC"].ToString().Trim();
                        obj_T_GEND_DETALLE_INFRACCION.FEC_EMISION = Convert.ToDateTime(dr["FEC_EMISION"].ToString().Trim());
                        obj_T_GEND_DETALLE_INFRACCION.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_T_GEND_DETALLE_INFRACCION.STR_DOCUMENTO = dr["STR_DOCUMENTO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_T_GEND_DETALLE_INFRACCION;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_accion(T_GEND_DETALLE_INFRACCION o_T_GEND_DETALLE_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_paso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_UNIDAD_ACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_TipoDocTramite", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE==null?"0":CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Num_Doc_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.NUM_DOCU==null?"":o_T_GEND_DETALLE_INFRACCION.NUM_DOCU.ToString();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.XANO==null?"0":CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Segment_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC==null?"":o_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC;
                    cmd.Parameters.Add("In_Str_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.STR_DOCUMENTO == null ? "" : o_T_GEND_DETALLE_INFRACCION.STR_DOCUMENTO;
                    cmd.Parameters.Add("In_Fec_Emision", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_EMISION;
                    cmd.Parameters.Add("In_observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.OBSERVACION==null?"":o_T_GEND_DETALLE_INFRACCION.OBSERVACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_DETALLE_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_elimina_accion(T_GEND_DETALLE_INFRACCION o_T_GEND_DETALLE_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_elimina_paso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_ACT;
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


        public Dictionary<string, object> prd_verifica_disposicion(string xid_detalle)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_verifica_dispocision", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_detalle_infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_detalle.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_verifica_Cierre(string XID_UNIDAD_ACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_verifica_Cierre", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_UNIDAD_ACCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GEND_DETALLE_INFRACCION prd_det_RutaInfraccion(T_GEND_DETALLE_INFRACCION o_GEND_DETALLE_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_DetalleRutaInfraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_DETALLE_INFRACCION.XID_INFRACCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_DetalleInfraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_DetalleRuta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_DETALLE_INFRACCION obj_T_GEND_DETALLE_INFRACCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION();
                        obj_T_GEND_DETALLE_INFRACCION.ID_INFRACCION = Convert.ToInt32(dr["ID_INFRACCION"].ToString().Trim());
                        obj_T_GEND_DETALLE_INFRACCION.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.ID_DETALLE_INFRACCION = Convert.ToInt32(dr["ID_DETALLE_INFRACCION"].ToString().Trim());
                        obj_T_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION = CShrapEncryption.EncryptString(dr["ID_DETALLE_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.XID_UNIDAD_ACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DETALLE_INFRACCION.DESC_UNIDAD_ORGANICA = dr["DESC_UNIDAD_ORGANICA"].ToString().Trim();
                        obj_T_GEND_DETALLE_INFRACCION.DESC_ACCION = dr["DESC_UNIDAD_ACCION"].ToString().Trim();
                        obj_T_GEND_DETALLE_INFRACCION.NUM_PASO = dr["NUM_PASO"].ToString().Trim();
                        obj_T_GEND_DETALLE_INFRACCION.DATO_OBSERVACION = dr["DATO_OBSERVACION"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_T_GEND_DETALLE_INFRACCION;
                }
            }
        }

        public Dictionary<string, object> prd_det_SaveDatosComplementarios(T_GEND_DETALLE_INFRACCION o_T_GEND_DETALLE_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_Save_DatoComplementarios", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.DATO_OBSERVACION == null ? "" : o_T_GEND_DETALLE_INFRACCION.DATO_OBSERVACION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_pasoMulti(T_GEND_DETALLE_INFRACCION o_T_GEND_DETALLE_INFRACCION, XElement xEleInfraccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_paso_Multi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_INFRACCION, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_EleInfraccion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInfraccion.ToString();
                    
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_UNIDAD_ACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_TipoDocTramite", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE == null ? "0" : CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Num_Doc_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.NUM_DOCU == null ? "" : o_T_GEND_DETALLE_INFRACCION.NUM_DOCU.ToString();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.XANO == null ? "0" : CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Segment_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC == null ? "" : o_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC;

                    cmd.Parameters.Add("In_Str_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.STR_DOCUMENTO == null ? "" : o_T_GEND_DETALLE_INFRACCION.STR_DOCUMENTO;

                    cmd.Parameters.Add("In_Fec_Emision", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_EMISION;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.OBSERVACION == null ? "" : o_T_GEND_DETALLE_INFRACCION.OBSERVACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_DETALLE_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[16].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_ValidaInformacion(T_GEND_DETALLE_INFRACCION o_T_GEND_DETALLE_INFRACCION, XElement xEleInfraccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_Valida_pasoMulti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_EleInfraccion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInfraccion.ToString();

                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_UNIDAD_ACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_TipoDocTramite", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE == null ? "0" : CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Num_Doc_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.NUM_DOCU == null ? "" : o_T_GEND_DETALLE_INFRACCION.NUM_DOCU.ToString();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.XANO == null ? "0" : CShrapEncryption.DecryptString(o_T_GEND_DETALLE_INFRACCION.XANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Segment_Doc_Origen_Some", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC == null ? "" : o_T_GEND_DETALLE_INFRACCION.SEGMENT_DOC;
                    cmd.Parameters.Add("In_Fec_Emision", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_EMISION;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.OBSERVACION == null ? "" : o_T_GEND_DETALLE_INFRACCION.OBSERVACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_DETALLE_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_DETALLE_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    return result;
                }
            }
        }


    }
}

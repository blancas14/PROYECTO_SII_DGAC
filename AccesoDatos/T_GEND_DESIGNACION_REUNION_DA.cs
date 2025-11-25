using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_DESIGNACION_REUNION_DA : BaseConexion
    {
        public Dictionary<string, object> prd_Save_Designacion(T_GEND_DESIGNACION_REUNION obj_Designacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Save_Designacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certif_Reuniones", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Designacion.XID_CERTIF_REUNINES.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Designacion.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Designacion", OracleDbType.Date, ParameterDirection.Input).Value = obj_Designacion.FEC_DESIGNACION;
                    cmd.Parameters.Add("In_Flg_Recepcion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_Designacion.FLG_RECEPCION).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_Designacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(obj_Designacion.ID_USUARIO_REG);
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_Designacion.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Datos_Correo(T_GEND_DESIGNACION_REUNION obj_Designacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Datos_Para_Correo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certif_Reuniones", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Designacion.XID_CERTIF_REUNINES.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Designacion.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Razon_Social", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Orden_Fase", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Desc_Giro", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Asunto_Doc_STD", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Usuario_Correo_Insp", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Usuario_Correo_Admin", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Nombre_Inspector", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("Razon_Social", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Orden_Fase", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Desc_Giro", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Asunto_Doc_STD", cmd.Parameters[5].Value.ToString().Trim());
                    result.Add("Usuario_Correo_Insp", cmd.Parameters[6].Value.ToString().Trim());
                    result.Add("Usuario_Correo_Admin", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("Nombre_Inspector", cmd.Parameters[8].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public List<T_GEND_DESIGNACION_REUNION> prd_ListaActividadesJPC(T_GEND_DESIGNACION_REUNION obj_Designacion, string xid_situacion, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_ListaActividadesJPC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Designacion.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Char, ParameterDirection.Input).Value = xid_situacion.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Actividades", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GEND_DESIGNACION_REUNION> l_TGEND_DESIGNACION_REUNION = new  List<T_GEND_DESIGNACION_REUNION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_DESIGNACION_REUNION obj_TGEND_DESIGNACION_REUNION = new T_GEND_DESIGNACION_REUNION();
                        obj_TGEND_DESIGNACION_REUNION.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DESIGNACION_REUNION.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DESIGNACION_REUNION.XID_DESIGNACION_REUNION = CShrapEncryption.EncryptString(dr["ID_DESIGNACION_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DESIGNACION_REUNION.XID_CERTIF_REUNINES = CShrapEncryption.EncryptString(dr["ID_CERTIF_REUNIONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_DESIGNACION_REUNION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGEND_DESIGNACION_REUNION.RUC = dr["RUC"].ToString().Trim();
                        obj_TGEND_DESIGNACION_REUNION.DESC_GIRO = dr["DESC_GIRO"].ToString().Trim() + ' ' + dr["STR_RAP"].ToString().Trim();
                        if (dr["SUBCLASIFICACION_GIRO"].ToString().Trim() != "")
                            obj_TGEND_DESIGNACION_REUNION.DESC_GIRO += " (" + dr["SUBCLASIFICACION_GIRO"].ToString().Trim() + ")";
                        if (dr["MATRICULA_AERONAVE"].ToString().Trim() != "")
                            obj_TGEND_DESIGNACION_REUNION.DESC_GIRO += " MATRICULA DE AERONAVE " + dr["MATRICULA_AERONAVE"].ToString().Trim();
                        obj_TGEND_DESIGNACION_REUNION.STR_RAP = dr["STR_RAP"].ToString().Trim();
                        obj_TGEND_DESIGNACION_REUNION.FEC_INICIO_PROCESO = dr["FEC_INICIO_PROCESO"].ToString().Trim();
                        obj_TGEND_DESIGNACION_REUNION.ORDEN_FASE = dr["ORDEN_FASE"].ToString().Trim();
                        obj_TGEND_DESIGNACION_REUNION.STR_FEC_DESIGNACION = dr["FEC_DESIGNACION"].ToString().Trim();
                        obj_TGEND_DESIGNACION_REUNION.FLG_RESUELTO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESUELTO"].ToString().Trim()));
                        obj_TGEND_DESIGNACION_REUNION.FEC_RESPUESTA = dr["FEC_RESPUESTA"].ToString().Trim();
                        obj_TGEND_DESIGNACION_REUNION.FLG_RECEPCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RECEPCION"].ToString().Trim()));
                        obj_TGEND_DESIGNACION_REUNION.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());

                        obj_TGEND_DESIGNACION_REUNION.DESC_ESTADO_RESPUESTA = dr["DESC_ESTADO"].ToString().Trim();

                        l_TGEND_DESIGNACION_REUNION.Add(obj_TGEND_DESIGNACION_REUNION);
                    }

                    cn.Close();
                    return l_TGEND_DESIGNACION_REUNION;
                }
            }
        }

        public Dictionary<string, object> prd_RecepcionaActividad(T_GEND_DESIGNACION_REUNION obj_Designacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_RecepcionaActividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DesinacionReunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Designacion.XID_DESIGNACION_REUNION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = obj_Designacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_Designacion.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

    }
}

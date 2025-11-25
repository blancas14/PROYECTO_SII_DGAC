using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_PV_MOT_VUE_X_PER_AMB_DA : BaseConexion
    {
        public List<T_GEND_PV_MOT_VUE_X_PER_AMB> Prd_Obtener_Motivo_Permiso_WCF(string idPermisoAmbito)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_SELECT_MOTIVO_BY_PERMISO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(idPermisoAmbito.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Permiso_Ambito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PV_MOT_VUE_X_PER_AMB> l_GEND_PV_MOT_VUE_X_PER_AMB = new List<T_GEND_PV_MOT_VUE_X_PER_AMB>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PV_MOT_VUE_X_PER_AMB o_T_GEND_PV_MOT_VUE_X_PER_AMB = new T_GEND_PV_MOT_VUE_X_PER_AMB();
                        o_T_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOT_VUE_X_PER_AMB = CShrapEncryption.EncryptString(dr["ID_PV_MOT_VUE_X_PER_AMB"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PV_MOT_VUE_X_PER_AMB.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOTIVO_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_MOTIVO_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PV_MOT_VUE_X_PER_AMB.DESC_ESP = dr["DESC_ESP_MOTIVO"].ToString().Trim();
                        o_T_GEND_PV_MOT_VUE_X_PER_AMB.DESC_ENG = dr["DESC_ENG_MOTIVO"].ToString().Trim();
                        l_GEND_PV_MOT_VUE_X_PER_AMB.Add(o_T_GEND_PV_MOT_VUE_X_PER_AMB);
                    }
                    cn.Close();
                    return l_GEND_PV_MOT_VUE_X_PER_AMB;
                }
            }
        }

        public List<T_GEND_PV_MOT_VUE_X_PER_AMB> Prd_Pagina_Motivo_Vuelo_X_Permiso_Ambito(string cbxAmbito, string cbxAutorizacion, string cbxMotivoVuelo, int NumPag, int CantRegxPagina)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_PAG_MOT_VUE_X_PER_AMB", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = (cbxAmbito == null || DataUtil.NullString(cbxAmbito).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(cbxAmbito, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = (cbxAutorizacion == null || DataUtil.NullString(cbxAutorizacion).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(cbxAutorizacion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Motivo_vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = (cbxMotivoVuelo == null || DataUtil.NullString(cbxMotivoVuelo).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(cbxMotivoVuelo, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GEND_PV_MOT_VUE_X_PER_AMB> l_GEND_PV_MOT_VUE_X_PER_AMB = new List<T_GEND_PV_MOT_VUE_X_PER_AMB>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB = new T_GEND_PV_MOT_VUE_X_PER_AMB();
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOT_VUE_X_PER_AMB = CShrapEncryption.EncryptString(dr["ID_PV_MOT_VUE_X_PER_AMB"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.TIPO_AMBITO = DataUtil.NullString(dr["TIPO_AMBITO"]);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.TIPO_AUTORIZACION = DataUtil.NullString(dr["TIPO_AUTORIZACION"]);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOTIVO_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_MOTIVO_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.MOTIVO_VUELO = DataUtil.NullString(dr["MOTIVO_VUELO"]);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.DESC_ESP = DataUtil.NullString(dr["DESC_ESP_MOTIVO"]);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.DESC_ENG = DataUtil.NullString(dr["DESC_ENG_MOTIVO"]);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_PV_MOT_VUE_X_PER_AMB.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        l_GEND_PV_MOT_VUE_X_PER_AMB.Add(o_GEND_PV_MOT_VUE_X_PER_AMB);
                    }

                    cn.Close();
                    return l_GEND_PV_MOT_VUE_X_PER_AMB;
                }
            }
        }

        public T_GEND_PV_MOT_VUE_X_PER_AMB Prd_Detalle_Motivo_Vuelo_X_Permiso_Ambito(T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_DET_MOT_VUE_X_PER_AMB", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Mot_Vue_X_Per_Amb", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOT_VUE_X_PER_AMB.Trim(), VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOT_VUE_X_PER_AMB = CShrapEncryption.EncryptString(dr["ID_PV_MOT_VUE_X_PER_AMB"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.TIPO_AMBITO = dr["TIPO_AMBITO"].ToString().Trim();
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.TIPO_AUTORIZACION = dr["TIPO_AUTORIZACION"].ToString().Trim();
                        o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOTIVO_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_MOTIVO_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.MOTIVO_VUELO = DataUtil.NullString(dr["MOTIVO_VUELO"]);
                        o_GEND_PV_MOT_VUE_X_PER_AMB.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_PV_MOT_VUE_X_PER_AMB.ESTADO = dr["ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return o_GEND_PV_MOT_VUE_X_PER_AMB;
                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Motivo_Vuelo_X_Permiso_Ambito(T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_INSERT_MOT_VUE_X_PER_AMB", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_PERMISO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Motivo_vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOTIVO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GEND_PV_MOT_VUE_X_PER_AMB.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_PV_MOT_VUE_X_PER_AMB.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_PV_MOT_VUE_X_PER_AMB.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Actualiza_Motivo_Vuelo_X_Permiso_Ambito(T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_UPDATE_MOT_VUE_X_PER_AMB", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Mot_Vue_X_Per_Amb", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOT_VUE_X_PER_AMB, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_PERMISO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Motivo_vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_PV_MOT_VUE_X_PER_AMB.XID_PV_MOTIVO_VUELO, VariablesWeb.AuthKey));     
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GEND_PV_MOT_VUE_X_PER_AMB.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_PV_MOT_VUE_X_PER_AMB.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_PV_MOT_VUE_X_PER_AMB.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    return result;
                }
            }
        }
    }
}

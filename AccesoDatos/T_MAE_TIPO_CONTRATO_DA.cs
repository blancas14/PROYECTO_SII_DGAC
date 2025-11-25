using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_MAE_TIPO_CONTRATO_DA : BaseConexion
    {
        public List<T_MAE_TIPO_CONTRATO> prd_lista_tipo_contrato()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_lista_tipo_contrato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Contrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_CONTRATO> l_t_Mae_Tipo_Contrato = new List<T_MAE_TIPO_CONTRATO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CONTRATO o_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO();
                        o_MAE_TIPO_CONTRATO.ID_TIPO_CONTRATO = Convert.ToInt32(dr["ID_TIPO_CONTRATO"].ToString().Trim());
                        o_MAE_TIPO_CONTRATO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TIPO_CONTRATO.XID_TIPO_CONTRATO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONTRATO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_CONTRATO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_t_Mae_Tipo_Contrato.Add(o_MAE_TIPO_CONTRATO);
                    }

                    cn.Close();
                    return l_t_Mae_Tipo_Contrato;

                }
            }
        }

        public List<T_MAE_TIPO_CONTRATO> prd_pagina_tipo_contrato(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_pagina_tipo_contrato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_CONTRATO> T_MAE_TIPO_CONTRATO = new List<T_MAE_TIPO_CONTRATO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CONTRATO o_T_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO();
                        o_T_MAE_TIPO_CONTRATO.XID_CONDICION_LABORAL = CShrapEncryption.EncryptString(dr["ID_CONDICION_LABORAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_CONTRATO.CONDICION_LABORAL = dr["DESC_CONDICION"].ToString().Trim();
                        o_T_MAE_TIPO_CONTRATO.XID_TIPO_CONTRATO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONTRATO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_CONTRATO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_CONTRATO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_CONTRATO.FLG_VACACIONES = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VACACIONES"].ToString().Trim()));
                        o_T_MAE_TIPO_CONTRATO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        T_MAE_TIPO_CONTRATO.Add(o_T_MAE_TIPO_CONTRATO);
                    }

                    cn.Close();
                    return T_MAE_TIPO_CONTRATO;
                }
            }
        }

        public T_MAE_TIPO_CONTRATO prd_detalle_tipo_contrato(T_MAE_TIPO_CONTRATO o_MAE_TIPO_CONTRATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_detalle_tipo_contrato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_TIPO_CONTRATO.XID_TIPO_CONTRATO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_CONTRATO obj_TMAE_TIPO_CONTRATO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO();
                        obj_TMAE_TIPO_CONTRATO.ID_TIPO_CONTRATO = 0;
                        obj_TMAE_TIPO_CONTRATO.XID_CONDICION_LABORAL = CShrapEncryption.EncryptString(dr["ID_CONDICION_LABORAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_CONTRATO.CONDICION_LABORAL = dr["DESC_CONDICION_LABORAL"].ToString().Trim();
                        obj_TMAE_TIPO_CONTRATO.XID_TIPO_CONTRATO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONTRATO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_CONTRATO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_CONTRATO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_TIPO_CONTRATO.FLG_VACACIONES = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VACACIONES"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_CONTRATO;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_tipo_contrato(T_MAE_TIPO_CONTRATO o_MAE_TIPO_CONTRATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_inserta_tipo_contrato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Id_Condicion_Laboral", OracleDbType.Int32, ParameterDirection.Input).Value =DataUtil.ObjectToInt32( CShrapEncryption.DecryptString(o_MAE_TIPO_CONTRATO.XID_CONDICION_LABORAL,VariablesWeb.AuthKey) );
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_TIPO_CONTRATO.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Flg_Vacaciones", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_TIPO_CONTRATO.FLG_VACACIONES).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_TIPO_CONTRATO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_TIPO_CONTRATO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public Dictionary<string, object> prd_update_tipo_contrato(T_MAE_TIPO_CONTRATO o_MAE_TIPO_CONTRATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_update_tipo_contrato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Contrato", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_TIPO_CONTRATO.XID_TIPO_CONTRATO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Condicion_Laboral", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_MAE_TIPO_CONTRATO.XID_CONDICION_LABORAL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_TIPO_CONTRATO.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_TIPO_CONTRATO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Vacaciones", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_TIPO_CONTRATO.FLG_VACACIONES).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_TIPO_CONTRATO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_TIPO_CONTRATO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public List<T_MAE_TIPO_CONTRATO> PRD_GET_CONTRATO_BY_CLABORAL(string XID_CONDICION_LABORAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_GET_CONTRATO_BY_CLABORAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_COndicion_Laboral", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_CONDICION_LABORAL.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Contrato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_CONTRATO> l_t_Mae_Tipo_Contrato = new List<T_MAE_TIPO_CONTRATO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CONTRATO o_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO();
                        o_MAE_TIPO_CONTRATO.ID_TIPO_CONTRATO = Convert.ToInt32(dr["ID_TIPO_CONTRATO"].ToString().Trim());
                        o_MAE_TIPO_CONTRATO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TIPO_CONTRATO.XID_TIPO_CONTRATO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONTRATO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_CONTRATO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_t_Mae_Tipo_Contrato.Add(o_MAE_TIPO_CONTRATO);
                    }

                    cn.Close();
                    return l_t_Mae_Tipo_Contrato;

                }
            }
        }

    }
}

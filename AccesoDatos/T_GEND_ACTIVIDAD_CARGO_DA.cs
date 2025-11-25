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
    public class T_GEND_ACTIVIDAD_CARGO_DA : BaseConexion
    {
        public List<T_GEND_ACTIVIDAD_CARGO> prd_Search_Actividad_Cargo(T_GEND_ACTIVIDAD_CARGO p_Gend_Actividad_Cargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SEARCH_ACTIVIDAD_CARGO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cargo_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Actividad_Cargo.XID_CARGO_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Actividad_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_CARGO> l_Gend_Actividad_Cargo = new List<T_GEND_ACTIVIDAD_CARGO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_CARGO o_Gend_Actividad_Cargo = new T_GEND_ACTIVIDAD_CARGO();
                        o_Gend_Actividad_Cargo.XID_ACTIVIDAD_CARGO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ACTIVIDAD_CARGO"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Cargo.XID_CARGO_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CARGO_DGAC"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Cargo.NRO_ACTIVIDAD = DataUtil.ObjectToInt(dr["NRO_ACTIVIDAD"]);
                        o_Gend_Actividad_Cargo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Actividad_Cargo.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Actividad_Cargo.Add(o_Gend_Actividad_Cargo);
                    }

                    cn.Close();

                    return l_Gend_Actividad_Cargo;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Actividad_Cargo(T_GEND_ACTIVIDAD_CARGO o_Gend_Actividad_Cargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_ACTIVIDAD_CARGO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Cargo_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Cargo.XID_CARGO_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Cargo.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Actividad_Cargo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Actividad_Cargo.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Actividad_Cargo(T_GEND_ACTIVIDAD_CARGO o_Gend_Actividad_Cargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_ACTIVIDAD_CARGO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Actividad_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Cargo.XID_ACTIVIDAD_CARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Actividad_Cargo.XID_CARGO_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Actividad_Cargo.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Actividad_Cargo.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Actividad_Cargo.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Actividad_Cargo.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public List<T_GEND_ACTIVIDAD_CARGO> prd_Select_Actividad_Cargo(string XID_CARGO_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SELECT_ACTIVIDAD_CARGO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cargo_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CARGO_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Actividad_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_CARGO> l_Gend_Actividad_Cargo = new List<T_GEND_ACTIVIDAD_CARGO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_CARGO o_Gend_Actividad_Cargo = new T_GEND_ACTIVIDAD_CARGO();
                        o_Gend_Actividad_Cargo.XID_ACTIVIDAD_CARGO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ACTIVIDAD_CARGO"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Cargo.XID_CARGO_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CARGO_DGAC"]), VariablesWeb.AuthKey);
                        o_Gend_Actividad_Cargo.NRO_ACTIVIDAD = DataUtil.ObjectToInt(dr["NRO_ACTIVIDAD"]);
                        o_Gend_Actividad_Cargo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Gend_Actividad_Cargo.Add(o_Gend_Actividad_Cargo);
                    }

                    cn.Close();

                    return l_Gend_Actividad_Cargo;
                }
            }
        }

        public Dictionary<string, object> prd_Order_Actividad_Cargo(List<T_GEND_ACTIVIDAD_CARGO> l_Gend_Actividad_Cargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_ORDER_ACTIVIDAD_CARGO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Xml_Actividad_Cargo", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(l_Gend_Actividad_Cargo, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }
    }
}

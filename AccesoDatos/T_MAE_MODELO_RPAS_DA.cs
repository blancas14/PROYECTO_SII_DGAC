using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_MODELO_RPAS_DA : BaseConexion
    {
        public List<T_MAE_MODELO_RPAS> prd_Search_Modelo_Rpas(T_MAE_MODELO_RPAS p_Mae_Modelo_Rpas, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_SEARCH_MODELO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Modelo_Rpas.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Mae_Modelo_Rpas.XID_PAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Marca_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Mae_Modelo_Rpas.XID_MARCA_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Motor_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Mae_Modelo_Rpas.XID_TIPO_MOTOR_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Modelo_Rpas.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Modelo_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MODELO_RPAS> l_Mae_Modelo_Rpas = new List<T_MAE_MODELO_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas = new T_MAE_MODELO_RPAS();
                        o_Mae_Modelo_Rpas.XID_MODELO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MODELO_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Modelo_Rpas.XID_MARCA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCA_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Modelo_Rpas.XID_PAIS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PAIS"]), VariablesWeb.AuthKey);
                        o_Mae_Modelo_Rpas.XID_TIPO_MOTOR_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_MOTOR_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Modelo_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Modelo_Rpas.DESC_MARCA_RPAS = DataUtil.ObjectToString(dr["DESC_MARCA_RPAS"]);
                        o_Mae_Modelo_Rpas.DESC_PAIS = DataUtil.ObjectToString(dr["DESC_PAIS"]);
                        o_Mae_Modelo_Rpas.DESC_TIPO_MOTOR_RPAS = DataUtil.ObjectToString(dr["DESC_TIPO_MOTOR_RPAS"]);
                        o_Mae_Modelo_Rpas.CANT_MOTOR = DataUtil.ObjectToInt(dr["CANT_MOTOR"]);
                        o_Mae_Modelo_Rpas.FRECUENCIA = DataUtil.ObjectToString(dr["FRECUENCIA"]);
                        o_Mae_Modelo_Rpas.PESO_MAX_DESPEGUE = DataUtil.ObjectToString(dr["PESO_MAX_DESPEGUE"]);
                        o_Mae_Modelo_Rpas.MIN_AUTONOMIA = DataUtil.ObjectToInt(dr["MIN_AUTONOMIA"]);
                        o_Mae_Modelo_Rpas.NOM_MAN_OPERACION = DataUtil.ObjectToString(dr["NOM_MAN_OPERACION"]);
                        o_Mae_Modelo_Rpas.URL_MAN_OPERACION = DataUtil.ObjectToString(dr["URL_MAN_OPERACION"]);
                        o_Mae_Modelo_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Modelo_Rpas.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[8].Value));
                        l_Mae_Modelo_Rpas.Add(o_Mae_Modelo_Rpas);
                    }

                    cn.Close();

                    return l_Mae_Modelo_Rpas;
                }
            }
        }

        public T_MAE_MODELO_RPAS prd_Get_Modelo_Rpas(string XID_MODELO_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_GET_MODELO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Modelo_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_MODELO_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Modelo_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Modelo_Rpas = new T_MAE_MODELO_RPAS();
                        o_Mae_Modelo_Rpas.XID_MODELO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MODELO_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Modelo_Rpas.XID_MARCA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCA_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Modelo_Rpas.XID_PAIS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PAIS"]), VariablesWeb.AuthKey);
                        o_Mae_Modelo_Rpas.XID_TIPO_MOTOR_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_MOTOR_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Modelo_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Modelo_Rpas.DESC_MARCA_RPAS = DataUtil.ObjectToString(dr["DESC_MARCA_RPAS"]);
                        o_Mae_Modelo_Rpas.DESC_PAIS = DataUtil.ObjectToString(dr["DESC_PAIS"]);
                        o_Mae_Modelo_Rpas.DESC_TIPO_MOTOR_RPAS = DataUtil.ObjectToString(dr["DESC_TIPO_MOTOR_RPAS"]);
                        o_Mae_Modelo_Rpas.CANT_MOTOR = DataUtil.ObjectToInt(dr["CANT_MOTOR"]);
                        o_Mae_Modelo_Rpas.FRECUENCIA = DataUtil.ObjectToString(dr["FRECUENCIA"]);
                        o_Mae_Modelo_Rpas.PESO_MAX_DESPEGUE = DataUtil.ObjectToString(dr["PESO_MAX_DESPEGUE"]);
                        o_Mae_Modelo_Rpas.MIN_AUTONOMIA = DataUtil.ObjectToInt(dr["MIN_AUTONOMIA"]);
                        o_Mae_Modelo_Rpas.NOM_MAN_OPERACION = DataUtil.ObjectToString(dr["NOM_MAN_OPERACION"]);
                        o_Mae_Modelo_Rpas.URL_MAN_OPERACION = DataUtil.ObjectToString(dr["URL_MAN_OPERACION"]);
                        o_Mae_Modelo_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Modelo_Rpas;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Modelo_Rpas(T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_INSERT_MODELO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Marca_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Modelo_Rpas.XID_MARCA_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Modelo_Rpas.XID_PAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Motor_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Modelo_Rpas.XID_TIPO_MOTOR_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Modelo_Rpas.DESCRIPCION);
                    cmd.Parameters.Add("In_Cant_Motor", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.CANT_MOTOR;
                    cmd.Parameters.Add("In_Frecuencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.FRECUENCIA;
                    cmd.Parameters.Add("In_Peso_Max_Despegue", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.PESO_MAX_DESPEGUE;
                    cmd.Parameters.Add("In_Min_Autonomia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.MIN_AUTONOMIA;
                    cmd.Parameters.Add("In_Nom_Man_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.NOM_MAN_OPERACION;
                    cmd.Parameters.Add("In_Url_Man_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.URL_MAN_OPERACION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Modelo_Rpas(T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_UPDATE_MODELO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Modelo_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Modelo_Rpas.XID_MODELO_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Marca_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Modelo_Rpas.XID_MARCA_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Modelo_Rpas.XID_PAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Motor_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Modelo_Rpas.XID_TIPO_MOTOR_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Modelo_Rpas.DESCRIPCION);
                    cmd.Parameters.Add("In_Cant_Motor", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.CANT_MOTOR;
                    cmd.Parameters.Add("In_Frecuencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.FRECUENCIA;
                    cmd.Parameters.Add("In_Peso_Max_Despegue", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.PESO_MAX_DESPEGUE;
                    cmd.Parameters.Add("In_Min_Autonomia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.MIN_AUTONOMIA;
                    cmd.Parameters.Add("In_Nom_Man_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.NOM_MAN_OPERACION;
                    cmd.Parameters.Add("In_Url_Man_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.URL_MAN_OPERACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Modelo_Rpas.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Modelo_Rpas.FEC_ACT;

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

        //public List<T_MAE_MODELO_RPAS> prd_Select_Modelo_Rpas(string XID_MARCA_RPAS)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_SELECT_MODELO_RPAS", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("In_Id_Marca_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_MARCA_RPAS, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("Out_Cur_Modelo_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            List<T_MAE_MODELO_RPAS> l_Mae_Modelo_Rpas = new List<T_MAE_MODELO_RPAS>();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas = new T_MAE_MODELO_RPAS();
        //                o_Mae_Modelo_Rpas.XID_MODELO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MODELO_RPAS"]), VariablesWeb.AuthKey);
        //                o_Mae_Modelo_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
        //                l_Mae_Modelo_Rpas.Add(o_Mae_Modelo_Rpas);
        //            }

        //            cn.Close();

        //            return l_Mae_Modelo_Rpas;
        //        }
        //    }
        //}
    }
}

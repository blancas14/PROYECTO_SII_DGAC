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
    public class T_GEND_MARCADOR_TRABAJADOR_DA : BaseConexion
    {
        public List<T_GEND_MARCADOR_TRABAJADOR> prd_Search_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR p_Gend_Marcador_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_SEARCH_MARCADOR_TRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Gend_Marcador_Trabajador.XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Marcador_Trabajador.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Id_MTrabajador", OracleDbType.Int32, ParameterDirection.Input).Value = p_Gend_Marcador_Trabajador.ID_MTRABAJADOR;
                    cmd.Parameters.Add("Out_Cur_Marcador_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_MARCADOR_TRABAJADOR> l_Gend_Marcador_Trabajador = new List<T_GEND_MARCADOR_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador = new T_GEND_MARCADOR_TRABAJADOR();
                        o_Gend_Marcador_Trabajador.XID_MARCADOR_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Gend_Marcador_Trabajador.XID_MARCADOR_ASISTENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_ASISTENCIA"]), VariablesWeb.AuthKey);
                        o_Gend_Marcador_Trabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Gend_Marcador_Trabajador.ID_MTRABAJADOR = DataUtil.ObjectToInt(dr["ID_MTRABAJADOR"]);
                        o_Gend_Marcador_Trabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Gend_Marcador_Trabajador.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Marcador_Trabajador.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Marcador_Trabajador.Add(o_Gend_Marcador_Trabajador);
                    }

                    cn.Close();

                    return l_Gend_Marcador_Trabajador;
                }
            }
        }

        public List<T_TEMP_MTRABAJADOR> prd_Search_MTrabajador(T_TEMP_MTRABAJADOR p_Temp_MTrabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_SEARCH_MTRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Temp_MTrabajador.XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Temp_MTrabajador.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Id_MTrabajador", OracleDbType.Int32, ParameterDirection.Input).Value = p_Temp_MTrabajador.ID_MTRABAJADOR;
                    cmd.Parameters.Add("Out_Cur_MTrabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_TEMP_MTRABAJADOR> l_Temp_MTrabajador = new List<T_TEMP_MTRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Temp_MTrabajador = new T_TEMP_MTRABAJADOR();
                        o_Temp_MTrabajador.XID_T_MTRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_T_MTRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Temp_MTrabajador.XID_MARCADOR_ASISTENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_ASISTENCIA"]), VariablesWeb.AuthKey);
                        o_Temp_MTrabajador.ID_MTRABAJADOR = DataUtil.ObjectToInt(dr["ID_MTRABAJADOR"]);
                        o_Temp_MTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Temp_MTrabajador.PASSWORD = DataUtil.ObjectToString(dr["PASSWORD"]);
                        o_Temp_MTrabajador.PRIVILEGIO = DataUtil.ObjectToInt(dr["PRIVILEGIO"]);
                        o_Temp_MTrabajador.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Temp_MTrabajador.Add(o_Temp_MTrabajador);
                    }

                    cn.Close();

                    return l_Temp_MTrabajador;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_MTrabajador(T_TEMP_MTRABAJADOR o_Temp_MTrabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_INSERT_MTRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Temp_MTrabajador.XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_MTrabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Temp_MTrabajador.ID_MTRABAJADOR;
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Temp_MTrabajador.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Temp_MTrabajador.PASSWORD;
                    cmd.Parameters.Add("In_Privilegio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Temp_MTrabajador.PRIVILEGIO;
                    cmd.Parameters.Add("In_Flg_Habilitado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Temp_MTrabajador.FLG_HABILITADO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Temp_MTrabajador.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Temp_MTrabajador.FEC_REG;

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

        //public T_GEND_MARCADOR_TRABAJADOR prd_Get_Marcador_Trabajador(string XID_MARCADOR_TRABAJADOR)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_GET_MARCADOR_TRABAJADOR", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("In_Id_Marcador_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_MARCADOR_TRABAJADOR, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("Out_Cur_Marcador_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador = null;

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                o_Gend_Marcador_Trabajador = new T_GEND_MARCADOR_TRABAJADOR();
        //                o_Gend_Marcador_Trabajador.XID_MARCADOR_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_TRABAJADOR"]), VariablesWeb.AuthKey);
        //                o_Gend_Marcador_Trabajador.ID_MARCADOR_ASISTENCIA = DataUtil.ObjectToInt(dr["ID_MARCADOR_ASISTENCIA"]);
        //                o_Gend_Marcador_Trabajador.COD_EVALUACION = DataUtil.ObjectToString(dr["COD_EVALUACION"]);
        //                o_Gend_Marcador_Trabajador.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
        //                o_Gend_Marcador_Trabajador.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
        //            }

        //            cn.Close();

        //            return o_Gend_Marcador_Trabajador;
        //        }
        //    }
        //}

        //public Dictionary<string, object> prd_Insert_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_INSERT_MARCADOR_TRABAJADOR", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.ID_MARCADOR_ASISTENCIA;
        //            cmd.Parameters.Add("In_Cod_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.COD_EVALUACION;
        //            cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.ID_USUARIO_REG;
        //            cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.FEC_REG;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            cn.Close();

        //            Dictionary<string, object> result = new Dictionary<string, object>();

        //            result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
        //            result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

        //            return result;
        //        }
        //    }
        //}

        //public Dictionary<string, object> prd_Update_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_UPDATE_MARCADOR_TRABAJADOR", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.ID_MARCADOR_ASISTENCIA;
        //            cmd.Parameters.Add("In_Id_Marcador_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Marcador_Trabajador.XID_MARCADOR_TRABAJADOR, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.ID_USUARIO_ACT;
        //            cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.FEC_ACT;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            cn.Close();

        //            Dictionary<string, object> result = new Dictionary<string, object>();

        //            result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
        //            result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

        //            return result;
        //        }
        //    }
        //}

        public Dictionary<string, object> prd_MoveAll_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_MALL_MARCADOR_TRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Marcador_Trabajador.XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.FEC_REG;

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

        //public Dictionary<string, object> prd_RemoveAll_Marcador_Trabajador(T_GEND_MARCADOR_TRABAJADOR o_Gend_Marcador_Trabajador)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_REMOVEALL_MARCADOR_TRABAJADOR", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.ID_MARCADOR_ASISTENCIA;
        //            cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.ID_USUARIO_ACT;
        //            cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Marcador_Trabajador.FEC_ACT;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            cn.Close();

        //            Dictionary<string, object> result = new Dictionary<string, object>();

        //            result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
        //            result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

        //            return result;
        //        }
        //    }
        //}

        //public List<T_GEND_MARCADOR_TRABAJADOR> prd_Select_Marcador_Trabajador(int ID_MARCADOR_ASISTENCIA)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_SELECT_MARCADOR_TRABAJADOR", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MARCADOR_ASISTENCIA;
        //            cmd.Parameters.Add("Out_Cur_Marcador_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            List<T_GEND_MARCADOR_TRABAJADOR> l_Mae_Marcador_Trabajador = new List<T_GEND_MARCADOR_TRABAJADOR>();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                T_GEND_MARCADOR_TRABAJADOR o_Mae_Marcador_Trabajador = new T_GEND_MARCADOR_TRABAJADOR();
        //                o_Mae_Marcador_Trabajador.XID_MARCADOR_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_TRABAJADOR"]), VariablesWeb.AuthKey);
        //                o_Mae_Marcador_Trabajador.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
        //                l_Mae_Marcador_Trabajador.Add(o_Mae_Marcador_Trabajador);
        //            }

        //            cn.Close();

        //            return l_Mae_Marcador_Trabajador;
        //        }
        //    }
        //}
    }
}

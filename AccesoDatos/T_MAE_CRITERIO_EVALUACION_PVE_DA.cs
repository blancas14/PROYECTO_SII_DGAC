using Entidades.Helpers;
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
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_CRITERIO_EVALUACION_PVE_DA : BaseConexion
    {
        public List<T_MAE_CRITERIO_EVALUACION_PVE> prd_Search_Criterio_Evaluacion_Pve(T_MAE_CRITERIO_EVALUACION_PVE p_Mae_Criterio_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEARCH_CRITERIO_EVAL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Criterio_Evaluacion_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Criterio_Evaluacion_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("Out_Cur_Criterio_Eval_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Opcion_Criterio_Eval", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CRITERIO_EVALUACION_PVE> l_Mae_Criterio_Evaluacion_Pve = new List<T_MAE_CRITERIO_EVALUACION_PVE>();
                    List<T_GEND_OPCION_CRITERIO_EVAL> l_Gend_Opcion_Criterio_Eval = new List<T_GEND_OPCION_CRITERIO_EVAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_OPCION_CRITERIO_EVAL o_Gend_Opcion_Criterio_Eval = new T_GEND_OPCION_CRITERIO_EVAL();
                        o_Gend_Opcion_Criterio_Eval.XID_OPCION_CRITERIO_EVAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_OPCION_CRITERIO_EVAL"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Opcion_Criterio_Eval.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Opcion_Criterio_Eval.Add(o_Gend_Opcion_Criterio_Eval);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve = new T_MAE_CRITERIO_EVALUACION_PVE();
                        o_Mae_Criterio_Evaluacion_Pve.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Criterio_Evaluacion_Pve.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Criterio_Evaluacion_Pve.ID_CONTROL_FORMULARIO_PVE = DataUtil.ObjectToInt(dr["ID_CONTROL_FORMULARIO_PVE"]);
                        o_Mae_Criterio_Evaluacion_Pve.NRO_CRITERIO = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.NOMBRE_CRITERIO = DataUtil.ObjectToString(dr["NOMBRE_CRITERIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Criterio_Evaluacion_Pve.DESC_DIM_EVALUACION = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION"]);
                        o_Mae_Criterio_Evaluacion_Pve.DESC_CONTROL_FORMULARIO = DataUtil.ObjectToString(dr["DESC_CONTROL_FORMULARIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.FLG_COMENTARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_COMENTARIO"]));
                        o_Mae_Criterio_Evaluacion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Criterio_Evaluacion_Pve.NewIndex = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.OldIndex = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.List_Opcion_Criterio_Eval = l_Gend_Opcion_Criterio_Eval.Where(o => o.XID_CRITERIO_EVALUACION_PVE == o_Mae_Criterio_Evaluacion_Pve.XID_CRITERIO_EVALUACION_PVE).ToList();
                        l_Mae_Criterio_Evaluacion_Pve.Add(o_Mae_Criterio_Evaluacion_Pve);
                    }

                    cn.Close();

                    return l_Mae_Criterio_Evaluacion_Pve;
                }
            }
        }

        public T_MAE_CRITERIO_EVALUACION_PVE prd_Get_Criterio_Evaluacion_Pve(string XID_CRITERIO_EVALUACION_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_CRITERIO_EVAL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Criterio_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CRITERIO_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Criterio_Eval_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Criterio_Evaluacion_Pve = new T_MAE_CRITERIO_EVALUACION_PVE();
                        o_Mae_Criterio_Evaluacion_Pve.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Criterio_Evaluacion_Pve.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Criterio_Evaluacion_Pve.ID_CONTROL_FORMULARIO_PVE = DataUtil.ObjectToInt(dr["ID_CONTROL_FORMULARIO_PVE"]);
                        o_Mae_Criterio_Evaluacion_Pve.NRO_CRITERIO = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.NOMBRE_CRITERIO = DataUtil.ObjectToString(dr["NOMBRE_CRITERIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Criterio_Evaluacion_Pve.DESC_DIM_EVALUACION = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION"]);
                        o_Mae_Criterio_Evaluacion_Pve.DESC_CONTROL_FORMULARIO = DataUtil.ObjectToString(dr["DESC_CONTROL_FORMULARIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.FLG_COMENTARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_COMENTARIO"]));
                        o_Mae_Criterio_Evaluacion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Criterio_Evaluacion_Pve.NewIndex = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.OldIndex = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
                    }

                    cn.Close();

                    return o_Mae_Criterio_Evaluacion_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Criterio_Evaluacion_Pve(T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INSERT_CRITERIO_EVAL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Dim_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Criterio_Evaluacion_Pve.XID_DIM_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Control_Formulario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.ID_CONTROL_FORMULARIO_PVE;
                    cmd.Parameters.Add("In_Nombre_Criterio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.NOMBRE_CRITERIO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Xml_Opcion_Criterio_Eval", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Mae_Criterio_Evaluacion_Pve.List_Opcion_Criterio_Eval, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Criterio_Evaluacion_Pve.FLG_COMENTARIO); 
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Criterio_Evaluacion_Pve(T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_CRITERIO_EVAL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Criterio_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Criterio_Evaluacion_Pve.XID_CRITERIO_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Dim_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Criterio_Evaluacion_Pve.XID_DIM_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Control_Formulario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.ID_CONTROL_FORMULARIO_PVE;
                    cmd.Parameters.Add("In_Nombre_Criterio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.NOMBRE_CRITERIO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Xml_Opcion_Criterio_Eval", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Mae_Criterio_Evaluacion_Pve.List_Opcion_Criterio_Eval, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Criterio_Evaluacion_Pve.FLG_COMENTARIO);
                    cmd.Parameters.Add("In_NewIndex", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.NewIndex;
                    cmd.Parameters.Add("In_OldIndex", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.OldIndex;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Criterio_Evaluacion_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Criterio_Evaluacion_Pve.FEC_ACT;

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

        public List<T_MAE_CRITERIO_EVALUACION_PVE> prd_Select_Criterio_Evaluacion_Pve(string XID_DIM_EVALUACION_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SELECT_CRITERIO_EVAL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dim_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_DIM_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Criterio_Eval_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CRITERIO_EVALUACION_PVE> l_Mae_Criterio_Evaluacion_Pve = new List<T_MAE_CRITERIO_EVALUACION_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve = new T_MAE_CRITERIO_EVALUACION_PVE();
                        o_Mae_Criterio_Evaluacion_Pve.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Criterio_Evaluacion_Pve.NRO_CRITERIO = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]); 
                        o_Mae_Criterio_Evaluacion_Pve.NOMBRE_CRITERIO = DataUtil.ObjectToString(dr["NOMBRE_CRITERIO"]);
                        o_Mae_Criterio_Evaluacion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Criterio_Evaluacion_Pve.FLG_COMENTARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_COMENTARIO"]));
                        o_Mae_Criterio_Evaluacion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Mae_Criterio_Evaluacion_Pve.Add(o_Mae_Criterio_Evaluacion_Pve);
                    }

                    cn.Close();

                    return l_Mae_Criterio_Evaluacion_Pve;
                }
            }
        }

        //public List<T_MAE_CRITERIO_EVALUACION_PVE> prd_GetAll_Criterio_Evaluacion_Pve(string XID_DIM_EVALUACION_PVE)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GETALL_CRITERIO_EVAL_PVE", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("In_Id_Dim_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_DIM_EVALUACION_PVE, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("Out_Cur_Criterio_Eval_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            List<T_MAE_CRITERIO_EVALUACION_PVE> l_Mae_Criterio_Evaluacion_Pve = new List<T_MAE_CRITERIO_EVALUACION_PVE>();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve = new T_MAE_CRITERIO_EVALUACION_PVE();
        //                o_Mae_Criterio_Evaluacion_Pve.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
        //                o_Mae_Criterio_Evaluacion_Pve.NRO_CRITERIO = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
        //                o_Mae_Criterio_Evaluacion_Pve.NOMBRE_CRITERIO = DataUtil.ObjectToString(dr["NOMBRE_CRITERIO"]);
        //                o_Mae_Criterio_Evaluacion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
        //                o_Mae_Criterio_Evaluacion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
        //                o_Mae_Criterio_Evaluacion_Pve.NewIndex = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
        //                o_Mae_Criterio_Evaluacion_Pve.OldIndex = DataUtil.ObjectToInt(dr["NRO_CRITERIO"]);
        //                l_Mae_Criterio_Evaluacion_Pve.Add(o_Mae_Criterio_Evaluacion_Pve);
        //            }

        //            cn.Close();

        //            return l_Mae_Criterio_Evaluacion_Pve;
        //        }
        //    }
        //}

        public Dictionary<string, object> prd_Order_Criterio_Evaluacion_Pve(List<T_MAE_CRITERIO_EVALUACION_PVE> l_Mae_Criterio_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_ORDER_CRITERIO_EVAL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Xml_Criterio_Eval_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(l_Mae_Criterio_Evaluacion_Pve, VariablesWeb.AuthKey));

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

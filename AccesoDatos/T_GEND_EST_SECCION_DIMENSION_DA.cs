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
    public class T_GEND_EST_SECCION_DIMENSION_DA : BaseConexion
    {
        public List<T_GEND_EST_SECCION_DIMENSION> prd_Search_Est_Seccion_Dimension(T_GEND_EST_SECCION_DIMENSION p_Gend_Est_Seccion_Dimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEA_EST_SECCION_DIMENSION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Gend_Est_Seccion_Dimension.XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Est_Seccion_Dimension.FLG_ESTADO);
                    cmd.Parameters.Add("Out_Cur_Est_Seccion_Dimension", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Est_Seccion_Criterio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Opcion_Criterio_Eval", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_EST_SECCION_DIMENSION> l_Gend_Est_Seccion_Dimension = new List<T_GEND_EST_SECCION_DIMENSION>();
                    List<T_GEND_EST_SECCION_CRITERIO> l_Gend_Est_Seccion_Criterio = new List<T_GEND_EST_SECCION_CRITERIO>();
                    List<T_GEND_OPCION_CRITERIO_EVAL> l_Gend_Opcion_Criterio_Eval = new List<T_GEND_OPCION_CRITERIO_EVAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_OPCION_CRITERIO_EVAL o_Gend_Opcion_Criterio_Eval = new T_GEND_OPCION_CRITERIO_EVAL();
                        o_Gend_Opcion_Criterio_Eval.XID_OPCION_CRITERIO_EVAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_OPCION_CRITERIO_EVAL"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.XID_EST_SECCION_CRITERIO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EST_SECCION_CRITERIO"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Opcion_Criterio_Eval.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Opcion_Criterio_Eval.Add(o_Gend_Opcion_Criterio_Eval);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_EST_SECCION_CRITERIO o_Gend_Est_Seccion_Criterio = new T_GEND_EST_SECCION_CRITERIO();
                        o_Gend_Est_Seccion_Criterio.XID_EST_SECCION_CRITERIO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EST_SECCION_CRITERIO"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Criterio.XID_EST_SECCION_DIMENSION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EST_SECCION_DIMENSION"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Criterio.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Criterio.ID_CONTROL_FORMULARIO_PVE = DataUtil.ObjectToInt(dr["ID_CONTROL_FORMULARIO_PVE"]);
                        o_Gend_Est_Seccion_Criterio.DESC_CRITERIO_EVALUACION = DataUtil.ObjectToString(dr["DESC_CRITERIO_EVALUACION"]);
                        o_Gend_Est_Seccion_Criterio.FLG_COMENTARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_COMENTARIO"]));
                        o_Gend_Est_Seccion_Criterio.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Est_Seccion_Criterio.List_Opcion_Criterio_Eval = l_Gend_Opcion_Criterio_Eval.Where(o => o.XID_CRITERIO_EVALUACION_PVE == o_Gend_Est_Seccion_Criterio.XID_CRITERIO_EVALUACION_PVE && o.XID_EST_SECCION_CRITERIO == o_Gend_Est_Seccion_Criterio.XID_EST_SECCION_CRITERIO).ToList();
                        l_Gend_Est_Seccion_Criterio.Add(o_Gend_Est_Seccion_Criterio);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension = new T_GEND_EST_SECCION_DIMENSION();
                        o_Gend_Est_Seccion_Dimension.XID_EST_SECCION_DIMENSION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EST_SECCION_DIMENSION"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.DESC_DIM_EVALUACION = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION"]);
                        o_Gend_Est_Seccion_Dimension.DESC_ESTRUCTURA_SECCION = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_SECCION"]);
                        o_Gend_Est_Seccion_Dimension.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Est_Seccion_Dimension.List_Est_Seccion_Criterio = l_Gend_Est_Seccion_Criterio.Where(o => o.XID_EST_SECCION_DIMENSION == o_Gend_Est_Seccion_Dimension.XID_EST_SECCION_DIMENSION).ToList();
                        l_Gend_Est_Seccion_Dimension.Add(o_Gend_Est_Seccion_Dimension);
                    }

                    cn.Close();

                    return l_Gend_Est_Seccion_Dimension;
                }
            }
        }

        public T_GEND_EST_SECCION_DIMENSION prd_Get_Est_Seccion_Dimension(string XID_EST_SECCION_DIMENSION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_EST_SECCION_DIMENSION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Est_Seccion_Dimension", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_EST_SECCION_DIMENSION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Est_Seccion_Dimension", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Est_Seccion_Criterio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension = null;
                    List<T_GEND_EST_SECCION_CRITERIO> l_Gend_Est_Seccion_Criterio = new List<T_GEND_EST_SECCION_CRITERIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_EST_SECCION_CRITERIO o_Gend_Est_Seccion_Criterio = new T_GEND_EST_SECCION_CRITERIO();
                        o_Gend_Est_Seccion_Criterio.XID_EST_SECCION_CRITERIO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EST_SECCION_CRITERIO"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Criterio.XID_EST_SECCION_DIMENSION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EST_SECCION_DIMENSION"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Criterio.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Criterio.DESC_CRITERIO_EVALUACION = DataUtil.ObjectToString(dr["DESC_CRITERIO_EVALUACION"]);
                        o_Gend_Est_Seccion_Criterio.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Est_Seccion_Criterio.Add(o_Gend_Est_Seccion_Criterio);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Est_Seccion_Dimension = new T_GEND_EST_SECCION_DIMENSION();
                        o_Gend_Est_Seccion_Dimension.XID_EST_SECCION_DIMENSION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EST_SECCION_DIMENSION"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.DESC_DIM_EVALUACION = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION"]);
                        o_Gend_Est_Seccion_Dimension.DESC_ESTRUCTURA_SECCION = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_SECCION"]);
                        o_Gend_Est_Seccion_Dimension.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Est_Seccion_Dimension.XIDS_CRITERIO_EVALUACION_PVE = l_Gend_Est_Seccion_Criterio.Select(o => o.XID_CRITERIO_EVALUACION_PVE).ToList();
                        o_Gend_Est_Seccion_Dimension.List_Est_Seccion_Criterio = l_Gend_Est_Seccion_Criterio;
                    }

                    cn.Close();

                    return o_Gend_Est_Seccion_Dimension;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Est_Seccion_Dimension(T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INS_EST_SECCION_DIMENSION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estructura_Seccion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Est_Seccion_Dimension.XID_ESTRUCTURA_SECCION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Dim_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Est_Seccion_Dimension.XID_DIM_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Xml_Criterio_Evaluacion_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Gend_Est_Seccion_Dimension.XIDS_CRITERIO_EVALUACION_PVE, VariablesWeb.AuthKey)); 
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Est_Seccion_Dimension.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Est_Seccion_Dimension.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Est_Seccion_Dimension(T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UDP_EST_SECCION_DIMENSION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Est_Seccion_Dimension", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Est_Seccion_Dimension.XID_EST_SECCION_DIMENSION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estructura_Seccion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Est_Seccion_Dimension.XID_ESTRUCTURA_SECCION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Dim_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Est_Seccion_Dimension.XID_DIM_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Xml_Criterio_Evaluacion_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Gend_Est_Seccion_Dimension.XIDS_CRITERIO_EVALUACION_PVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Est_Seccion_Dimension.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Est_Seccion_Dimension.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Est_Seccion_Dimension.FEC_ACT;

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

        public List<T_GEND_EST_SECCION_DIMENSION> prd_Select_Est_Seccion_Dimension(string XID_ESTRUCTURA_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEL_EST_SECCION_DIMENSION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Est_Seccion_Dimension", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_EST_SECCION_DIMENSION> l_Gend_Est_Seccion_Dimension = new List<T_GEND_EST_SECCION_DIMENSION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension = new T_GEND_EST_SECCION_DIMENSION();
                        o_Gend_Est_Seccion_Dimension.XID_EST_SECCION_DIMENSION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EST_SECCION_DIMENSION"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Est_Seccion_Dimension.DESC_DIM_EVALUACION = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION"]);
                        o_Gend_Est_Seccion_Dimension.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Est_Seccion_Dimension.Add(o_Gend_Est_Seccion_Dimension);
                    }

                    cn.Close();

                    return l_Gend_Est_Seccion_Dimension;
                }
            }
        }
    }
}

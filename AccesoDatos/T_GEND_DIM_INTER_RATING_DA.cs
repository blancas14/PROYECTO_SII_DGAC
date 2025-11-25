using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_DIM_INTER_RATING_DA : BaseConexion
    {
        public List<T_GEND_DIM_INTER_RATING> prd_Search_Dim_Inter_Rating(T_GEND_DIM_INTER_RATING p_Gend_Dim_Inter_Rating)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEARCH_DIM_INTER_RATING", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inter_Rating_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Dim_Inter_Rating.XID_INTER_RATING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Dim_Inter_Rating.FLG_ESTADO);
                    cmd.Parameters.Add("Out_Cur_Dim_Inter_Rating", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Criterio_Inter_Rating", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Opcion_Criterio_Eval", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_DIM_INTER_RATING> l_Gend_Dim_Inter_Rating = new List<T_GEND_DIM_INTER_RATING>();
                    List<T_GEND_CRITERIO_INTER_RATING> l_Gend_Criterio_Inter_Rating = new List<T_GEND_CRITERIO_INTER_RATING>();
                    List<T_GEND_OPCION_CRITERIO_EVAL> l_Gend_Opcion_Criterio_Eval = new List<T_GEND_OPCION_CRITERIO_EVAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_OPCION_CRITERIO_EVAL o_Gend_Opcion_Criterio_Eval = new T_GEND_OPCION_CRITERIO_EVAL();
                        o_Gend_Opcion_Criterio_Eval.XID_OPCION_CRITERIO_EVAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_OPCION_CRITERIO_EVAL"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.NRO_OPCION_CRITERIO = DataUtil.ObjectToInt(dr["NRO_OPCION_CRITERIO"]);
                        o_Gend_Opcion_Criterio_Eval.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Opcion_Criterio_Eval.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Opcion_Criterio_Eval.Add(o_Gend_Opcion_Criterio_Eval);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        var o_Gend_Criterio_Inter_Rating = new T_GEND_CRITERIO_INTER_RATING();
                        o_Gend_Criterio_Inter_Rating.XID_CRITERIO_INTER_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_INTER_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Inter_Rating.XID_DIM_INTER_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_INTER_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Inter_Rating.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Inter_Rating.ID_CONTROL_FORMULARIO_PVE = DataUtil.ObjectToInt(dr["ID_CONTROL_FORMULARIO_PVE"]);
                        o_Gend_Criterio_Inter_Rating.NOMBRE_CRITERIO = DataUtil.ObjectToString(dr["NOMBRE_CRITERIO"]);
                        o_Gend_Criterio_Inter_Rating.DESC_CRITERIO_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_CRITERIO_EVALUACION_PVE"]);
                        o_Gend_Criterio_Inter_Rating.FLG_COMENTARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_COMENTARIO"]));
                        o_Gend_Criterio_Inter_Rating.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Criterio_Inter_Rating.List_Opcion_Criterio_Eval = l_Gend_Opcion_Criterio_Eval.Where(o => o.XID_CRITERIO_EVALUACION_PVE == o_Gend_Criterio_Inter_Rating.XID_CRITERIO_EVALUACION_PVE).ToList();
                        l_Gend_Criterio_Inter_Rating.Add(o_Gend_Criterio_Inter_Rating);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Gend_Dim_Inter_Rating = new T_GEND_DIM_INTER_RATING();
                        o_Gend_Dim_Inter_Rating.XID_DIM_INTER_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_INTER_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.XID_INTER_RATING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INTER_RATING_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Gend_Dim_Inter_Rating.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Dim_Inter_Rating.List_Criterio_Inter_Rating = l_Gend_Criterio_Inter_Rating.Where(o => o.XID_DIM_INTER_RATING == o_Gend_Dim_Inter_Rating.XID_DIM_INTER_RATING).ToList();
                        l_Gend_Dim_Inter_Rating.Add(o_Gend_Dim_Inter_Rating);
                    }

                    cn.Close();

                    return l_Gend_Dim_Inter_Rating;
                }
            }
        }

        public T_GEND_DIM_INTER_RATING prd_Get_Dim_Inter_Rating(string XID_DIM_INTER_RATING)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_DIM_INTER_RATING", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dim_Inter_Rating", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_DIM_INTER_RATING, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Dim_Inter_Rating", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Criterio_Inter_Rating", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_DIM_INTER_RATING o_Gend_Dim_Inter_Rating = null;
                    List<T_GEND_CRITERIO_INTER_RATING> l_Gend_Criterio_Inter_Rating = new List<T_GEND_CRITERIO_INTER_RATING>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_CRITERIO_INTER_RATING o_Gend_Criterio_Inter_Rating = new T_GEND_CRITERIO_INTER_RATING();
                        o_Gend_Criterio_Inter_Rating.XID_CRITERIO_INTER_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_INTER_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Inter_Rating.XID_DIM_INTER_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_INTER_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Inter_Rating.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Inter_Rating.DESC_CRITERIO_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_CRITERIO_EVALUACION_PVE"]);
                        o_Gend_Criterio_Inter_Rating.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Criterio_Inter_Rating.Add(o_Gend_Criterio_Inter_Rating);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Dim_Inter_Rating = new T_GEND_DIM_INTER_RATING();
                        o_Gend_Dim_Inter_Rating.XID_DIM_INTER_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_INTER_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.XID_INTER_RATING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INTER_RATING_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Inter_Rating.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Gend_Dim_Inter_Rating.XIDS_CRITERIO_EVALUACION_PVE = l_Gend_Criterio_Inter_Rating.Select(o => o.XID_CRITERIO_EVALUACION_PVE).ToList();
                        o_Gend_Dim_Inter_Rating.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Dim_Inter_Rating;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Dim_Inter_Rating(T_GEND_DIM_INTER_RATING o_Gend_Dim_Inter_Rating)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_DIM_INTER_RATING", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Dim_Inter_Rating", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Dim_Inter_Rating.XID_DIM_INTER_RATING, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Xml_Dim_Evaluacion_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Gend_Dim_Inter_Rating.XIDS_CRITERIO_EVALUACION_PVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Dim_Inter_Rating.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Dim_Inter_Rating.FEC_ACT;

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

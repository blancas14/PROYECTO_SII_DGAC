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
    public class T_GEND_SECCION_RATING_FORM_DA : BaseConexion
    {
        public List<T_GEND_SECCION_RATING_FORM> prd_Search_Seccion_Rating_Form(T_GEND_SECCION_RATING_FORM p_Gend_Seccion_Rating_Form)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEARCH_SECCION_RATING_FORM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Rating_Form_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Seccion_Rating_Form.XID_RATING_FORM_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Seccion_Rating_Form.FLG_ESTADO);
                    cmd.Parameters.Add("Out_Cur_Seccion_Rating_Form", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dim_Rating_Form", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Criterio_Rating_Form", OracleDbType.RefCursor).Direction = ParameterDirection.Output; 
                    cmd.Parameters.Add("Out_Cur_Opcion_Criterio_Eval", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dim_Score_Rating", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_SECCION_RATING_FORM> l_Gend_Seccion_Rating_Form = new List<T_GEND_SECCION_RATING_FORM>();
                    List<T_GEND_DIM_RATING_FORM> l_Gend_Dim_Rating_Form = new List<T_GEND_DIM_RATING_FORM>();
                    List<T_GEND_CRITERIO_RATING_FORM> l_Gend_Criterio_Rating_Form = new List<T_GEND_CRITERIO_RATING_FORM>();
                    List<T_GEND_OPCION_CRITERIO_EVAL> l_Gend_Opcion_Criterio_Eval = new List<T_GEND_OPCION_CRITERIO_EVAL>();
                    List<T_GEND_DIM_SCORE_RATING> l_Gend_Dim_Score_Rating = new List<T_GEND_DIM_SCORE_RATING>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GEND_DIM_SCORE_RATING o_Gend_Dim_Score_Rating = new T_GEND_DIM_SCORE_RATING();
                        o_Gend_Dim_Score_Rating.XID_DIM_SCORE_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_SCORE_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Score_Rating.XID_SECCION_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SECCION_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Score_Rating.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Score_Rating.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Gend_Dim_Score_Rating.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Dim_Score_Rating.Add(o_Gend_Dim_Score_Rating);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GEND_OPCION_CRITERIO_EVAL o_Gend_Opcion_Criterio_Eval = new T_GEND_OPCION_CRITERIO_EVAL();
                        o_Gend_Opcion_Criterio_Eval.XID_OPCION_CRITERIO_EVAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_OPCION_CRITERIO_EVAL"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.NRO_OPCION_CRITERIO = DataUtil.ObjectToInt(dr["NRO_OPCION_CRITERIO"]);
                        o_Gend_Opcion_Criterio_Eval.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Opcion_Criterio_Eval.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Opcion_Criterio_Eval.Add(o_Gend_Opcion_Criterio_Eval);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_CRITERIO_RATING_FORM o_Gend_Criterio_Rating_Form = new T_GEND_CRITERIO_RATING_FORM();
                        o_Gend_Criterio_Rating_Form.XID_CRITERIO_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Rating_Form.XID_DIM_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Rating_Form.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Criterio_Rating_Form.ID_CONTROL_FORMULARIO_PVE = DataUtil.ObjectToInt(dr["ID_CONTROL_FORMULARIO_PVE"]);
                        o_Gend_Criterio_Rating_Form.NOMBRE_CRITERIO = DataUtil.ObjectToString(dr["NOMBRE_CRITERIO"]);
                        o_Gend_Criterio_Rating_Form.DESC_CRITERIO_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_CRITERIO_EVALUACION_PVE"]);
                        o_Gend_Criterio_Rating_Form.FLG_COMENTARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_COMENTARIO"]));
                        o_Gend_Criterio_Rating_Form.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Criterio_Rating_Form.List_Opcion_Criterio_Eval = l_Gend_Opcion_Criterio_Eval.Where(o => o.XID_CRITERIO_EVALUACION_PVE == o_Gend_Criterio_Rating_Form.XID_CRITERIO_EVALUACION_PVE).ToList();
                        l_Gend_Criterio_Rating_Form.Add(o_Gend_Criterio_Rating_Form);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_DIM_RATING_FORM o_Gend_Dim_Rating_Form = new T_GEND_DIM_RATING_FORM();
                        o_Gend_Dim_Rating_Form.XID_DIM_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.XID_SECCION_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SECCION_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Gend_Dim_Rating_Form.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Dim_Rating_Form.List_Criterio_Rating_Form = l_Gend_Criterio_Rating_Form.Where(o => o.XID_DIM_RATING_FORM == o_Gend_Dim_Rating_Form.XID_DIM_RATING_FORM).ToList();
                        l_Gend_Dim_Rating_Form.Add(o_Gend_Dim_Rating_Form);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form = new T_GEND_SECCION_RATING_FORM();
                        o_Gend_Seccion_Rating_Form.XID_SECCION_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SECCION_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Seccion_Rating_Form.XID_RATING_FORM_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RATING_FORM_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Seccion_Rating_Form.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Seccion_Rating_Form.DESC_ESTRUCTURA_SECCION_PVE = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_SECCION_PVE"]);
                        o_Gend_Seccion_Rating_Form.DESC_ESTRUCTURA_PARTE_PVE = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_PARTE_PVE"]);
                        o_Gend_Seccion_Rating_Form.NRO_SECCION = DataUtil.ObjectToInt(dr["NRO_SECCION"]);
                        o_Gend_Seccion_Rating_Form.NOMBRE_PARTIAL_SCORE = DataUtil.ObjectToString(dr["NOMBRE_PARTIAL_SCORE"]);
                        o_Gend_Seccion_Rating_Form.FLG_COMENTARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_COMENTARIO"]));
                        o_Gend_Seccion_Rating_Form.FLG_PARTIAL_SCORE = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PARTIAL_SCORE"]));
                        o_Gend_Seccion_Rating_Form.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Seccion_Rating_Form.List_Dim_Rating_Form = l_Gend_Dim_Rating_Form.Where(o => o.XID_SECCION_RATING_FORM == o_Gend_Seccion_Rating_Form.XID_SECCION_RATING_FORM).ToList();
                        o_Gend_Seccion_Rating_Form.List_Dim_Score_Rating = l_Gend_Dim_Score_Rating.Where(o => o.XID_SECCION_RATING_FORM == o_Gend_Seccion_Rating_Form.XID_SECCION_RATING_FORM).ToList();
                        l_Gend_Seccion_Rating_Form.Add(o_Gend_Seccion_Rating_Form);
                    }

                    cn.Close();

                    return l_Gend_Seccion_Rating_Form;
                }
            }
        }

        public T_GEND_SECCION_RATING_FORM prd_Get_Seccion_Rating_Form(string XID_SECCION_RATING_FORM)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_SECCION_RATING_FORM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Seccion_Rating_Form", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_SECCION_RATING_FORM, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Seccion_Rating_Form", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dim_Rating_Form", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dim_Score_Rating", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form = null;
                    List<T_GEND_DIM_RATING_FORM> l_Gend_Dim_Rating_Form = new List<T_GEND_DIM_RATING_FORM>();
                    List<T_GEND_DIM_SCORE_RATING> l_Gend_Dim_Score_Rating = new List<T_GEND_DIM_SCORE_RATING>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_DIM_SCORE_RATING o_Gend_Dim_Score_Rating = new T_GEND_DIM_SCORE_RATING();
                        o_Gend_Dim_Score_Rating.XID_DIM_SCORE_RATING = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_SCORE_RATING"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Score_Rating.XID_SECCION_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SECCION_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Score_Rating.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Score_Rating.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Gend_Dim_Score_Rating.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Dim_Score_Rating.Add(o_Gend_Dim_Score_Rating);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_DIM_RATING_FORM o_Gend_Dim_Rating_Form = new T_GEND_DIM_RATING_FORM();
                        o_Gend_Dim_Rating_Form.XID_DIM_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.XID_SECCION_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SECCION_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.XID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Dim_Rating_Form.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Gend_Dim_Rating_Form.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Dim_Rating_Form.Add(o_Gend_Dim_Rating_Form);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Seccion_Rating_Form = new T_GEND_SECCION_RATING_FORM();
                        o_Gend_Seccion_Rating_Form.XID_SECCION_RATING_FORM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SECCION_RATING_FORM"]), VariablesWeb.AuthKey);
                        o_Gend_Seccion_Rating_Form.XID_RATING_FORM_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RATING_FORM_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Seccion_Rating_Form.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Seccion_Rating_Form.DESC_ESTRUCTURA_SECCION_PVE = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_SECCION_PVE"]);
                        o_Gend_Seccion_Rating_Form.FLG_COMENTARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_COMENTARIO"]));
                        o_Gend_Seccion_Rating_Form.FLG_PARTIAL_SCORE = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PARTIAL_SCORE"]));
                        o_Gend_Seccion_Rating_Form.NOMBRE_PARTIAL_SCORE = DataUtil.ObjectToString(dr["NOMBRE_PARTIAL_SCORE"]);
                        o_Gend_Seccion_Rating_Form.XIDS_DIM_EVALUACION_PVE = l_Gend_Dim_Rating_Form.Select(o => o.XID_DIM_EVALUACION_PVE).ToList();
                        o_Gend_Seccion_Rating_Form.XIDS_DIM_EVALUACION_PVE_2 = l_Gend_Dim_Score_Rating.Select(o => o.XID_DIM_EVALUACION_PVE).ToList();
                        o_Gend_Seccion_Rating_Form.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Seccion_Rating_Form;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Seccion_Rating_Form(T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_SECCION_RATING_FORM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Seccion_Rating_Form", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Seccion_Rating_Form.XID_SECCION_RATING_FORM, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Partial_Score", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Seccion_Rating_Form.NOMBRE_PARTIAL_SCORE;
                    cmd.Parameters.Add("In_Flg_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Seccion_Rating_Form.FLG_COMENTARIO);
                    cmd.Parameters.Add("In_Flg_Partial_Score", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Seccion_Rating_Form.FLG_PARTIAL_SCORE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Seccion_Rating_Form.FLG_ESTADO);
                    cmd.Parameters.Add("In_Xml_Dim_Evaluacion_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Gend_Seccion_Rating_Form.XIDS_DIM_EVALUACION_PVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Seccion_Rating_Form.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Seccion_Rating_Form.FEC_ACT;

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

        public Dictionary<string, object> prd_Update_Dim_Score_Rating(T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_DIM_SCORE_RATING", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Seccion_Rating_Form", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Seccion_Rating_Form.XID_SECCION_RATING_FORM, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Xml_Dim_Evaluacion_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Gend_Seccion_Rating_Form.XIDS_DIM_EVALUACION_PVE_2, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Partial_Score", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Seccion_Rating_Form.FLG_PARTIAL_SCORE);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Seccion_Rating_Form.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Seccion_Rating_Form.FEC_ACT;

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

        //public List<T_GEND_SECCION_RATING_FORM> prd_Select_Seccion_Rating_Form()
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SELECT_ESTRUCTURA_EXAM_PVE", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("Out_Cur_Seccion_Rating_Form", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            List<T_GEND_SECCION_RATING_FORM> l_Gend_Seccion_Rating_Form = new List<T_GEND_SECCION_RATING_FORM>();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                T_GEND_SECCION_RATING_FORM o_Gend_Seccion_Rating_Form = new T_GEND_SECCION_RATING_FORM();
        //                o_Gend_Seccion_Rating_Form.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
        //                o_Gend_Seccion_Rating_Form.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
        //                l_Gend_Seccion_Rating_Form.Add(o_Gend_Seccion_Rating_Form);
        //            }

        //            cn.Close();

        //            return l_Gend_Seccion_Rating_Form;
        //        }
        //    }
        //}
    }
}

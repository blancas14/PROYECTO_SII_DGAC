using AccesoDatos.Base;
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

namespace AccesoDatos
{
    public class T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA : BaseConexion
    {
        public List<T_MAE_ANO> prd_Select_Ano()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SELECT_ANO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ANO> l_Mae_Ano = new List<T_MAE_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Mae_Ano = new T_MAE_ANO();
                        o_Mae_Ano.XANO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_Mae_Ano.DESCRIPCION = DataUtil.ObjectToString(dr["DESC_ANO"]);
                        l_Mae_Ano.Add(o_Mae_Ano);
                    }

                    cn.Close();

                    return l_Mae_Ano;
                }
            }
        }

        public List<T_MAE_MES> prd_Select_Mes()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SELECT_MES", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_Mae_Mes = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_Mae_Mes = new T_MAE_MES();
                        o_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_Mae_Mes.DESCRIPCION = DataUtil.ObjectToString(dr["DESC_MES"]);
                        l_Mae_Mes.Add(o_Mae_Mes);
                    }

                    cn.Close();

                    return l_Mae_Mes;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_Select_Escuela()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SELECT_ESCUELA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        l_Genm_Persona_Juridica.Add(o_Genm_Persona_Juridica);
                    }

                    cn.Close();

                    return l_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_MAE_CATEGORIA_PVE> prd_Select_Categoria()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SELECT_CATEGORIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Categoria_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CATEGORIA_PVE> l_Mae_Categoria_Pve = new List<T_MAE_CATEGORIA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CATEGORIA_PVE o_Mae_Categoria_Pve = new T_MAE_CATEGORIA_PVE();
                        o_Mae_Categoria_Pve.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Categoria_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Categoria_Pve.Add(o_Mae_Categoria_Pve);
                    }

                    cn.Close();

                    return l_Mae_Categoria_Pve;
                }
            }
        }

        public List<T_AUX_RESULT_EXAM_TEORICO_PVE> prd_Search_Resultado(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SELECT_RESULTADO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Escuela", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ESCUELA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_CATEGORIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resultado_Exam_Teorico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_AUX_RESULT_EXAM_TEORICO_PVE> l_Aux_Result_Exam_Teorico_Pve = new List<T_AUX_RESULT_EXAM_TEORICO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_AUX_RESULT_EXAM_TEORICO_PVE o_Aux_Result_Exam_Teorico_Pve = new T_AUX_RESULT_EXAM_TEORICO_PVE();
                        o_Aux_Result_Exam_Teorico_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Aux_Result_Exam_Teorico_Pve.VALOR = DataUtil.ObjectToInt32(dr["VALOR"]);
                        o_Aux_Result_Exam_Teorico_Pve.COLOR = DataUtil.ObjectToString(dr["COLOR"]);
                        l_Aux_Result_Exam_Teorico_Pve.Add(o_Aux_Result_Exam_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Aux_Result_Exam_Teorico_Pve;
                }
            }
        }

        public List<T_AUX_RESULT_EXAM_TEORICO_PVE> prd_Search_No_Examen(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SELECT_NO_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Escuela", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ESCUELA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_CATEGORIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resultado_Exam_Teorico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_AUX_RESULT_EXAM_TEORICO_PVE> l_Aux_Result_Exam_Teorico_Pve = new List<T_AUX_RESULT_EXAM_TEORICO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_AUX_RESULT_EXAM_TEORICO_PVE o_Aux_Result_Exam_Teorico_Pve = new T_AUX_RESULT_EXAM_TEORICO_PVE();
                        o_Aux_Result_Exam_Teorico_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Aux_Result_Exam_Teorico_Pve.VALOR = DataUtil.ObjectToInt32(dr["VALOR"]);
                        o_Aux_Result_Exam_Teorico_Pve.FLG_APROBADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_APROBADO"]));
                        l_Aux_Result_Exam_Teorico_Pve.Add(o_Aux_Result_Exam_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Aux_Result_Exam_Teorico_Pve;
                }
            }
        }

        public T_AUX_RESULT_EXAM_TEORICO_PVE prd_Get_Total(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_GET_TOTAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Escuela", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ESCUELA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_CATEGORIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resultado_Exam_Teorico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_AUX_RESULT_EXAM_TEORICO_PVE o_Aux_Result_Exam_Teorico_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Aux_Result_Exam_Teorico_Pve = new T_AUX_RESULT_EXAM_TEORICO_PVE();
                        o_Aux_Result_Exam_Teorico_Pve.TOTAL_APROBADO = DataUtil.ObjectToInt(dr["TOTAL_APROBADO"]);
                        o_Aux_Result_Exam_Teorico_Pve.TOTAL_DESAPROBADO = DataUtil.ObjectToInt(dr["TOTAL_DESAPROBADO"]);
                        o_Aux_Result_Exam_Teorico_Pve.TOTAL_EXAMEN_TEORICO = DataUtil.ObjectToInt(dr["TOTAL_EXAMEN_TEORICO"]);
                        o_Aux_Result_Exam_Teorico_Pve.TOTAL_USUARIO = DataUtil.ObjectToInt(dr["TOTAL_USUARIO"]);
                        o_Aux_Result_Exam_Teorico_Pve.TOTAL_ESCUELA = DataUtil.ObjectToInt(dr["TOTAL_ESCUELA"]);
                    }

                    cn.Close();

                    return o_Aux_Result_Exam_Teorico_Pve;
                }
            }
        }

        public List<T_AUX_RESULT_EXAM_TEORICO_PVE> prd_Search_Escuela(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SEARCH_ESCUELA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Escuela", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ESCUELA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_CATEGORIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_AUX_RESULT_EXAM_TEORICO_PVE> l_Aux_Result_Exam_Teorico_Pve = new List<T_AUX_RESULT_EXAM_TEORICO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_AUX_RESULT_EXAM_TEORICO_PVE o_Aux_Result_Exam_Teorico_Pve = new T_AUX_RESULT_EXAM_TEORICO_PVE();
                        o_Aux_Result_Exam_Teorico_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Aux_Result_Exam_Teorico_Pve.VALOR = DataUtil.ObjectToInt32(dr["VALOR"]);
                        l_Aux_Result_Exam_Teorico_Pve.Add(o_Aux_Result_Exam_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Aux_Result_Exam_Teorico_Pve;
                }
            }
        }

        public List<T_AUX_RESULT_EXAM_TEORICO_PVE> prd_Search_Categoria(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SEARCH_CATEGORIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Escuela", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ESCUELA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_CATEGORIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Categoria_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_AUX_RESULT_EXAM_TEORICO_PVE> l_Aux_Result_Exam_Teorico_Pve = new List<T_AUX_RESULT_EXAM_TEORICO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_AUX_RESULT_EXAM_TEORICO_PVE o_Aux_Result_Exam_Teorico_Pve = new T_AUX_RESULT_EXAM_TEORICO_PVE();
                        o_Aux_Result_Exam_Teorico_Pve.CATEGORIA = DataUtil.ObjectToString(dr["CATEGORIA"]);
                        o_Aux_Result_Exam_Teorico_Pve.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Aux_Result_Exam_Teorico_Pve.APROBADO = DataUtil.ObjectToInt32(dr["'APROBADO'"]);
                        o_Aux_Result_Exam_Teorico_Pve.DESAPROBADO = DataUtil.ObjectToInt32(dr["'DESAPROBADO'"]);
                        l_Aux_Result_Exam_Teorico_Pve.Add(o_Aux_Result_Exam_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Aux_Result_Exam_Teorico_Pve;
                }
            }
        }

        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Search_Examen_Teorico(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_EXAM_TEORICO_PVE.PRD_SEARCH_EXAMEN_TEORICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Escuela", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_ESCUELA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Aux_Dashboard_Exam_Teorico_Pve.XID_CATEGORIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Examen_Teorico_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EXAMEN_TEORICO_PVE> l_Genm_Examen_Teorico_Pve = new List<T_GENM_EXAMEN_TEORICO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EXAMEN_TEORICO_PVE o_Genm_Examen_Teorico_Pve = new T_GENM_EXAMEN_TEORICO_PVE();
                        o_Genm_Examen_Teorico_Pve.XID_EXAMEN_TEORICO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_TEORICO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.APE_NOMBRES = DataUtil.ObjectToString(dr["APE_NOMBRES"]);
                        o_Genm_Examen_Teorico_Pve.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.NOTA = DataUtil.ObjectToInt(dr["NOTA"]);
                        o_Genm_Examen_Teorico_Pve.NOTA_APROBATORIA = DataUtil.ObjectToInt(dr["NOTA_APROBATORIA"]);
                        o_Genm_Examen_Teorico_Pve.FLG_APROBADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_APROBADO"]));
                        o_Genm_Examen_Teorico_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[7].Value));
                        l_Genm_Examen_Teorico_Pve.Add(o_Genm_Examen_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Genm_Examen_Teorico_Pve;
                }
            }
        }
    }
}

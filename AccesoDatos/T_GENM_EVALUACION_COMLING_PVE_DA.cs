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
    public class T_GENM_EVALUACION_COMLING_PVE_DA : BaseConexion
    {
        public List<T_GENM_EVALUACION_COMLING_PVE> prd_Search_Evaluacion_Comling_Pve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_COMLING_PVE.PRD_SEARCH_EVAL_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Examen_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_ESTADO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Evaluacion_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION_DESDE;
                    cmd.Parameters.Add("In_Fecha_Evaluacion_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION_HASTA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Evaluacion_Comling_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_COMLING_PVE> l_Genm_Evaluacion_Comling_Pve = new List<T_GENM_EVALUACION_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();
                        o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_RESERVA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RESERVA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.COD_EVALUACION_COMLING = DataUtil.ObjectToString(dr["COD_EVALUACION_COMLING"]);
                        o_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Evaluacion_Comling_Pve.NOMBRE_PC = DataUtil.ObjectToString(dr["NOMBRE_PC"]);
                        o_Genm_Evaluacion_Comling_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_EXAMEN_COMLING_PVE = DataUtil.ObjectToString(dr["DESC_EXAMEN_COMLING_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_ESTADO_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_EVALUADOR = DataUtil.ObjectToString(dr["DESC_EVALUADOR"]);
                        o_Genm_Evaluacion_Comling_Pve.FLG_REVISADO = (DataUtil.ObjectToString(dr["FLG_REVISADO"]) == "4");
                        o_Genm_Evaluacion_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Evaluacion_Comling_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[9].Value));
                        l_Genm_Evaluacion_Comling_Pve.Add(o_Genm_Evaluacion_Comling_Pve);
                    }

                    cn.Close();

                    return l_Genm_Evaluacion_Comling_Pve;
                }
            }
        }

        public T_GENM_EVALUACION_COMLING_PVE prd_Get_Evaluacion_Comling_Pve(string XID_EVALUACION_COMLING_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_COMLING_PVE.PRD_GET_EVAL_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();
                        o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_RESERVA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RESERVA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.COD_EVALUACION_COMLING = DataUtil.ObjectToString(dr["COD_EVALUACION_COMLING"]);
                        o_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Evaluacion_Comling_Pve.NOMBRE_PC = DataUtil.ObjectToString(dr["NOMBRE_PC"]);
                        o_Genm_Evaluacion_Comling_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Evaluacion_Comling_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_EXAMEN_COMLING_PVE = DataUtil.ObjectToString(dr["DESC_EXAMEN_COMLING_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_ESTADO_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_VERSION_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_VERSION_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_LENGUAJE_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_EVALUADOR = DataUtil.ObjectToString(dr["DESC_EVALUADOR"]);
                        o_Genm_Evaluacion_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Evaluacion_Comling_Pve.NRO_CALIFICADOR = DataUtil.ObjectToInt32(dr["NRO_CALIFICADOR"]);
                        o_Genm_Evaluacion_Comling_Pve.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Evaluacion_Comling_Pve.CONFOR_CALIFI_LINGUISTICO = DataUtil.ObjectToString(dr["CONFOR_CALIFI_LINGUISTICO"]);
                        o_Genm_Evaluacion_Comling_Pve.CONFOR_CALIFI_OPERACIONAL = DataUtil.ObjectToString(dr["CONFOR_CALIFI_OPERACIONAL"]);

                    }

                    cn.Close();

                    return o_Genm_Evaluacion_Comling_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Evaluacion_Comling_Pve(T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_COMLING_PVE.PRD_UPD_EVAL_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Pronunciacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.PRONUNCIACION;
                    cmd.Parameters.Add("In_Estructura", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.ESTRUCTURA;
                    cmd.Parameters.Add("In_Vocabulario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.VOCABULARIO;
                    cmd.Parameters.Add("In_Fluidez", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.FLUIDEZ;
                    cmd.Parameters.Add("In_Comprension", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.COMPRENSION;
                    cmd.Parameters.Add("In_Interacciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.INTERACCIONES;
                    cmd.Parameters.Add("In_Resultado_Final", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.RESULTADO_FINAL;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Evaluacion_Comling_Pve.FEC_ACT;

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

        public List<T_GENM_EVALUACION_COMLING_PVE> prd_Bandeja_Evaluacion_Comling_Pve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_EXAMEN_PVE.PRD_BANDEJA_EVAL_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Examen_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_ESTADO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Evaluacion_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION_DESDE;
                    cmd.Parameters.Add("In_Fecha_Evaluacion_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION_HASTA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Evaluacion_Comling_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_COMLING_PVE> l_Genm_Evaluacion_Comling_Pve = new List<T_GENM_EVALUACION_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();
                        o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_RESERVA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RESERVA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.COD_EVALUACION_COMLING = DataUtil.ObjectToString(dr["COD_EVALUACION_COMLING"]);
                        o_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Evaluacion_Comling_Pve.NOMBRE_PC = DataUtil.ObjectToString(dr["NOMBRE_PC"]);
                        o_Genm_Evaluacion_Comling_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_EXAMEN_COMLING_PVE = DataUtil.ObjectToString(dr["DESC_EXAMEN_COMLING_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_ESTADO_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_EVALUADOR = DataUtil.ObjectToString(dr["DESC_EVALUADOR"]);
                        o_Genm_Evaluacion_Comling_Pve.FLG_REVISADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_REVISADO"]));
                        o_Genm_Evaluacion_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Evaluacion_Comling_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[9].Value));
                        l_Genm_Evaluacion_Comling_Pve.Add(o_Genm_Evaluacion_Comling_Pve);
                    }

                    cn.Close();

                    return l_Genm_Evaluacion_Comling_Pve;
                }
            }
        }

        public string prd_Get_Resultados_Comling_Pve(string XID_EVALUACION_COMLING_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_COMLING_PVE.PRD_GET_RESULTADOS_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resultados_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    string puntos_comprension = "0";
                    //T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        //o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();
                        puntos_comprension= DataUtil.ObjectToString(dr["cant_rptas_correctas"]);

                        //o_Genm_Evaluacion_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        //o_Genm_Evaluacion_Comling_Pve.NRO_CALIFICADOR = DataUtil.ObjectToInt32(dr["NRO_CALIFICADOR"]);
                        //o_Genm_Evaluacion_Comling_Pve.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);

                    }

                    cn.Close();

                    return puntos_comprension;
                }
            }
        }

    }
}

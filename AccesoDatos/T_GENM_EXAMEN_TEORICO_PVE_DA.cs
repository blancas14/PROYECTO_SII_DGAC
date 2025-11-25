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
    public class T_GENM_EXAMEN_TEORICO_PVE_DA : BaseConexion
    {
        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Search_Examen_Teorico_Pve(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXAMEN_TEORICO_PVE.PRD_SEARCH_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Examen_Teorico_Pve.XID_ESTADO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Evaluacion_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Examen_Teorico_Pve.XFECHA_EVALUACION_DESDE;
                    cmd.Parameters.Add("In_Fecha_Evaluacion_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Examen_Teorico_Pve.XFECHA_EVALUACION_HASTA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Examen_Teorico_Pve.FLG_ESTADO);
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
                        o_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Examen_Teorico_Pve.COD_EXAMEN_TEORICO = DataUtil.ObjectToString(dr["COD_EXAMEN_TEORICO"]);
                        o_Genm_Examen_Teorico_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Examen_Teorico_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Examen_Teorico_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Genm_Examen_Teorico_Pve.NOTA = DataUtil.ObjectToInt(dr["NOTA"]);
                        o_Genm_Examen_Teorico_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Examen_Teorico_Pve.APE_NOMBRES = DataUtil.ObjectToString(dr["APE_NOMBRES"]);
                        o_Genm_Examen_Teorico_Pve.NRO_EXAMEN_CATEGORIA = DataUtil.ObjectToInt(dr["NRO_EXAMEN_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_EVALUADOR = DataUtil.ObjectToString(dr["DESC_EVALUADOR"]);
                        o_Genm_Examen_Teorico_Pve.DESC_ESTADO_EXAMEN = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN"]);
                        o_Genm_Examen_Teorico_Pve.COD_CATEGORIA = DataUtil.ObjectToString(dr["COD_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.FLG_HISTORICO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_HISTORICO"]));
                        o_Genm_Examen_Teorico_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Examen_Teorico_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[9].Value));
                        l_Genm_Examen_Teorico_Pve.Add(o_Genm_Examen_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Genm_Examen_Teorico_Pve;
                }
            }
        }

        public T_GENM_EXAMEN_TEORICO_PVE prd_Get_Examen_Teorico_Pve(string XID_EXAMEN_TEORICO_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXAMEN_TEORICO_PVE.PRD_GET_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Examen_Teorico_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_EXAMEN_TEORICO_PVE o_Genm_Examen_Teorico_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Examen_Teorico_Pve = new T_GENM_EXAMEN_TEORICO_PVE();
                        o_Genm_Examen_Teorico_Pve.XID_EXAMEN_TEORICO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_TEORICO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Examen_Teorico_Pve.COD_EXAMEN_TEORICO = DataUtil.ObjectToString(dr["COD_EXAMEN_TEORICO"]);
                        o_Genm_Examen_Teorico_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Examen_Teorico_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Examen_Teorico_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Genm_Examen_Teorico_Pve.NOTA = DataUtil.ObjectToInt(dr["NOTA"]);
                        o_Genm_Examen_Teorico_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Examen_Teorico_Pve.APE_NOMBRES = DataUtil.ObjectToString(dr["APE_NOMBRES"]);
                        o_Genm_Examen_Teorico_Pve.NRO_EXAMEN_CATEGORIA = DataUtil.ObjectToInt(dr["NRO_EXAMEN_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_EVALUADOR = DataUtil.ObjectToString(dr["DESC_EVALUADOR"]);
                        o_Genm_Examen_Teorico_Pve.DESC_ESTADO_EXAMEN = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN"]);
                        o_Genm_Examen_Teorico_Pve.COD_CATEGORIA = DataUtil.ObjectToString(dr["COD_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.FLG_HISTORICO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_HISTORICO"]));
                        o_Genm_Examen_Teorico_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Examen_Teorico_Pve;
                }
            }
        }

        //public Dictionary<string, object> prd_Insert_Examen_Teorico_Pve(T_GENM_EXAMEN_TEORICO_PVE o_Genm_Examen_Teorico_Pve)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_EXAMEN_TEORICO_PVE.PRD_INSERT_EXAMEN_TEORICO_PVE", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("In_Id_Persona_Natural_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Examen_Teorico_Pve.XID_PERSONA_NATURAL_PVE, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("In_Fecha_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Examen_Teorico_Pve.XFECHA_EVALUACION;
        //            cmd.Parameters.Add("In_Hora_Inicial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Examen_Teorico_Pve.HORA_INICIAL;
        //            cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Teorico_Pve.ID_USUARIO_REG;
        //            cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Examen_Teorico_Pve.FEC_REG;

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

        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Select_Examen_Teorico_Pve(string XID_USUARIO_PVE, string XID_CATEGORIA_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXAMEN_TEORICO_PVE.PRD_SELECT_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Examen_Teorico_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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
                        o_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Examen_Teorico_Pve.COD_EXAMEN_TEORICO = DataUtil.ObjectToString(dr["COD_EXAMEN_TEORICO"]);
                        o_Genm_Examen_Teorico_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Examen_Teorico_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Examen_Teorico_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Genm_Examen_Teorico_Pve.NOTA = DataUtil.ObjectToInt(dr["NOTA"]);
                        o_Genm_Examen_Teorico_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Examen_Teorico_Pve.APE_NOMBRES = DataUtil.ObjectToString(dr["APE_NOMBRES"]);
                        o_Genm_Examen_Teorico_Pve.NRO_EXAMEN_CATEGORIA = DataUtil.ObjectToInt(dr["NRO_EXAMEN_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_EVALUADOR = DataUtil.ObjectToString(dr["DESC_EVALUADOR"]);
                        o_Genm_Examen_Teorico_Pve.DESC_ESTADO_EXAMEN = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN"]);
                        o_Genm_Examen_Teorico_Pve.COD_CATEGORIA = DataUtil.ObjectToString(dr["COD_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.FLG_HISTORICO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_HISTORICO"]));
                        o_Genm_Examen_Teorico_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Examen_Teorico_Pve.Add(o_Genm_Examen_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Genm_Examen_Teorico_Pve;
                }
            }
        }

        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Search_Preparar_Examen(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXAMEN_TEORICO_PVE.PRD_SEARCH_PREPARAR_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Examen_Teorico_Pve.NUMERO_DOCUMENTO;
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
                        o_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.COD_EXAMEN_TEORICO = DataUtil.ObjectToString(dr["COD_EXAMEN_TEORICO"]);
                        o_Genm_Examen_Teorico_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Examen_Teorico_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Examen_Teorico_Pve.APE_NOMBRES = DataUtil.ObjectToString(dr["APE_NOMBRES"]);
                        o_Genm_Examen_Teorico_Pve.COD_CATEGORIA = DataUtil.ObjectToString(dr["COD_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Examen_Teorico_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value)); 
                        l_Genm_Examen_Teorico_Pve.Add(o_Genm_Examen_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Genm_Examen_Teorico_Pve;
                }
            }
        }
    }
}

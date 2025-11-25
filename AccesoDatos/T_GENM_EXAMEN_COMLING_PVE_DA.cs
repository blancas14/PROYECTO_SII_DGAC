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
    public class T_GENM_EXAMEN_COMLING_PVE_DA : BaseConexion
    {
        public List<T_GENM_EXAMEN_COMLING_PVE> prd_Search_Examen_Comling_Pve(T_GENM_EXAMEN_COMLING_PVE p_Genm_Examen_Comling_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEARCH_EXAMEN_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Cod_Examen_Comling", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Examen_Comling_Pve.COD_EXAMEN_COMLING;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Examen_Comling_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Examen_Comling_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Examen_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EXAMEN_COMLING_PVE> l_Genm_Examen_Comling_Pve = new List<T_GENM_EXAMEN_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE();
                        o_Genm_Examen_Comling_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.ID_LENGUAJE_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_LENGUAJE_EXAMEN_PVE"]);
                        o_Genm_Examen_Comling_Pve.COD_EXAMEN_COMLING = DataUtil.ObjectToString(dr["COD_EXAMEN_COMLING"]);
                        o_Genm_Examen_Comling_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Examen_Comling_Pve.DESC_LENGUAJE_EXAMEN = DataUtil.ObjectToString(dr["DESC_LENGUAJE_EXAMEN"]);
                        o_Genm_Examen_Comling_Pve.DESC_ESTRUCTURA_EXAMEN = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_EXAMEN"]);
                        o_Genm_Examen_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Examen_Comling_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[6].Value));
                        l_Genm_Examen_Comling_Pve.Add(o_Genm_Examen_Comling_Pve);
                    }

                    cn.Close();

                    return l_Genm_Examen_Comling_Pve;
                }
            }
        }

        public T_GENM_EXAMEN_COMLING_PVE prd_Get_Examen_Comling_Pve(string XID_EXAMEN_COMLING_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_EXAMEN_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Examen_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Examen_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Examen_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve = null;
                    List<T_GEND_EXAMEN_TIPO_LICENCIA> l_Gend_Examen_Tipo_Licencia_Pve = new List<T_GEND_EXAMEN_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_EXAMEN_TIPO_LICENCIA o_Genm_Examen_Tipo_Licencia_Pve = new T_GEND_EXAMEN_TIPO_LICENCIA();
                        o_Genm_Examen_Tipo_Licencia_Pve.XID_EXAMEN_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Tipo_Licencia_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Tipo_Licencia_Pve.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Tipo_Licencia_Pve.DESC_TIPO_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_LICENCIA"]);
                        o_Genm_Examen_Tipo_Licencia_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Examen_Tipo_Licencia_Pve.Add(o_Genm_Examen_Tipo_Licencia_Pve);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE();
                        o_Genm_Examen_Comling_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.ID_LENGUAJE_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_LENGUAJE_EXAMEN_PVE"]);
                        o_Genm_Examen_Comling_Pve.COD_EXAMEN_COMLING = DataUtil.ObjectToString(dr["COD_EXAMEN_COMLING"]);
                        o_Genm_Examen_Comling_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Examen_Comling_Pve.DESC_LENGUAJE_EXAMEN = DataUtil.ObjectToString(dr["DESC_LENGUAJE_EXAMEN"]);
                        o_Genm_Examen_Comling_Pve.DESC_ESTRUCTURA_EXAMEN = DataUtil.ObjectToString(dr["DESC_ESTRUCTURA_EXAMEN"]);
                        o_Genm_Examen_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Examen_Comling_Pve.XID_TIPO_LICENCIA = l_Gend_Examen_Tipo_Licencia_Pve.Select(o => o.XID_TIPO_LICENCIA).ToArray();
                        o_Genm_Examen_Comling_Pve.Lista_Gend_Examen_Tipo_Licencia = l_Gend_Examen_Tipo_Licencia_Pve;
                    }

                    cn.Close();

                    return o_Genm_Examen_Comling_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Examen_Comling_Pve(T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INSERT_EXAMEN_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Examen_Comling_Pve.XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lenguaje_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Comling_Pve.ID_LENGUAJE_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Examen_Comling_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Xml_Tipo_Licencia", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Examen_Comling_Pve.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Comling_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Examen_Comling_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Examen_Comling_Pve(T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_EXAMEN_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Examen_Comling_Pve.XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Examen_Comling_Pve.XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lenguaje_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Comling_Pve.ID_LENGUAJE_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Examen_Comling_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Xml_Tipo_Licencia", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Examen_Comling_Pve.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Examen_Comling_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Comling_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Examen_Comling_Pve.FEC_ACT;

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

        public List<T_GENM_EXAMEN_COMLING_PVE> prd_Select_Examen_Comling_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SELECT_EXAMEN_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Examen_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EXAMEN_COMLING_PVE> l_Genm_Examen_Comling_Pve = new List<T_GENM_EXAMEN_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE();
                        o_Genm_Examen_Comling_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Examen_Comling_Pve.Add(o_Genm_Examen_Comling_Pve);
                    }

                    cn.Close();

                    return l_Genm_Examen_Comling_Pve;
                }
            }
        }
    }
}

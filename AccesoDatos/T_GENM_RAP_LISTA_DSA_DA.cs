using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_GENM_RAP_LISTA_DSA_DA : BaseConexion
    {
        public List<T_GENM_RAP_LISTA_DSA> prd_sel_rap_lista_dsa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_sel_rap_lista_dsa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RAP_LISTA_DSA> l_GENM_RAP_LISTA_DSA = new List<T_GENM_RAP_LISTA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RAP_LISTA_DSA o_T_GENM_RAP_LISTA_DSA = new T_GENM_RAP_LISTA_DSA();
                        o_T_GENM_RAP_LISTA_DSA.XID_RAP_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_RAP_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RAP_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_T_GENM_RAP_LISTA_DSA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();                        
                        l_GENM_RAP_LISTA_DSA.Add(o_T_GENM_RAP_LISTA_DSA);
                    }

                    cn.Close();
                    return l_GENM_RAP_LISTA_DSA;
                }
            }
        }

        public List<T_GENM_RAP_LISTA_DSA> prd_pag_lista_rap(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_pag_lista_rap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_DESCRIPCION", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RAP_LISTA_DSA> Rap = new List<T_GENM_RAP_LISTA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RAP_LISTA_DSA o_ListaRap = new T_GENM_RAP_LISTA_DSA();
                        o_ListaRap.ID_RAP_LISTA_DSA = Convert.ToInt32(dr["ID_RAP_LISTA_DSA"]);
                        o_ListaRap.XID_RAP_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_RAP_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ListaRap.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_ListaRap.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_ListaRap.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        Rap.Add(o_ListaRap);
                    }

                    cn.Close();
                    return Rap;
                }
            }
        }

        public T_GENM_RAP_LISTA_DSA prd_detalle_rap_lista(T_GENM_RAP_LISTA_DSA o_Rap_Lista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_detalle_rap_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Rap_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Rap_Lista.XID_RAP_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RAP_LISTA_DSA Rap = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Rap = new T_GENM_RAP_LISTA_DSA();
                        Rap.XID_RAP_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_RAP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        Rap.ID_RAP_LISTA_DSA = Convert.ToInt32(dr["ID_RAP_LISTA_DSA"]);
                        Rap.DESCRIPCION_RAP = dr["DESCRIPCION"].ToString();
                        Rap.XID_TIPO_SUSTENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_SUSTENTO"].ToString(), VariablesWeb.AuthKey);
                        Rap.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return Rap;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_rap_lista(T_GENM_RAP_LISTA_DSA o_Rap_Lista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_rap_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Sustento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Rap_Lista.XID_TIPO_SUSTENTO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rap_Lista.DESCRIPCION_RAP.Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rap_Lista.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Rap_Lista.FEC_REG;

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
        public Dictionary<string, object> prd_actualiza_rap_lista(T_GENM_RAP_LISTA_DSA o_Rap_Lista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_actualiza_rap_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Rap_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Rap_Lista.XID_RAP_LISTA_DSA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Sustento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Rap_Lista.XID_TIPO_SUSTENTO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rap_Lista.DESCRIPCION_RAP.Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rap_Lista.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rap_Lista.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rap_Lista.FLG_ESTADO).ToString();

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
    }
}

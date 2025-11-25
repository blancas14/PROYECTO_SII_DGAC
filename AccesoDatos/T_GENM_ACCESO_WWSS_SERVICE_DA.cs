using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_ACCESO_WWSS_SERVICE_DA : BaseConexion
    {
        //INSERTA ACCESOS
        public Dictionary<string, object> PRD_INSERTA_ACCESOS_USUARIO(T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE, XElement xEleService)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ACCESO_WWSS_SERVICE.PRD_INSERTA_ACCESOS_USUARIO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_xEleService", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleService.ToString();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_ACCESO_WWSS_SERVICE.XID_USUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_ACCESO_WWSS_SERVICE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_ACCESO_WWSS_SERVICE.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());
                    return result;
                }
            }
        }

        //LISTA ACCESOS
        public List<T_GENM_ACCESO_WWSS_SERVICE> PRD_PAG_ACCESO_SERVICE(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ACCESO_WWSS_SERVICE.PRD_PAG_USUARIO_ACCESO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_NombrePersona", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Persona", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ACCESO_WWSS_SERVICE> l_GENM_ACCESO_WWSS_SERVICE = new List<T_GENM_ACCESO_WWSS_SERVICE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ACCESO_WWSS_SERVICE o_T_GENM_ACCESO_WWSS_SERVICE = new T_GENM_ACCESO_WWSS_SERVICE();
                        o_T_GENM_ACCESO_WWSS_SERVICE.XID_ACCESO_WWSS_SERVICE = CShrapEncryption.EncryptString(dr["ID_ACCESO_WWSS_SERVICE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_ACCESO_WWSS_SERVICE.FULLNAME_PERSONA_NATURAL = dr["FULL_NAME"].ToString().Trim();
                        o_T_GENM_ACCESO_WWSS_SERVICE.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_ACCESO_WWSS_SERVICE.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                        o_T_GENM_ACCESO_WWSS_SERVICE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_ACCESO_WWSS_SERVICE.FEC_REG = Convert.ToDateTime(dr["FEC_REG"].ToString().Trim());
                        o_T_GENM_ACCESO_WWSS_SERVICE.LOGIN = dr["LOGIN"].ToString().Trim();

                        o_T_GENM_ACCESO_WWSS_SERVICE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_ACCESO_WWSS_SERVICE.Add(o_T_GENM_ACCESO_WWSS_SERVICE);
                    }

                    cn.Close();
                    return l_GENM_ACCESO_WWSS_SERVICE;
                }
            }
        }

        public T_GENM_ACCESO_WWSS_SERVICE PRD_DET_ACCESO_WWSS_SERVICE(T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ACCESO_WWSS_SERVICE.PRD_DET_ACCESO_WWSS_SERVICE", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_acceso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32( CShrapEncryption.DecryptString(o_GENM_ACCESO_WWSS_SERVICE.XID_ACCESO_WWSS_SERVICE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Acceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_WWSS_SERVICE> L_MAE_WWSS_SERVICE = new List<T_MAE_WWSS_SERVICE>();

                    //CURSOR PARA LAS PERSONAS
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_ACCESO_WWSS_SERVICE.XID_ACCESO_WWSS_SERVICE = CShrapEncryption.EncryptString(dr["ID_ACCESO_WWSS_SERVICE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_ACCESO_WWSS_SERVICE.FULLNAME_PERSONA_NATURAL = dr["FULL_NAME"].ToString().Trim();
                        o_GENM_ACCESO_WWSS_SERVICE.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                        o_GENM_ACCESO_WWSS_SERVICE.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    //CURSOR PARA LOS ACCESOS
                    foreach (DataRow dr1 in ds.Tables[1].Rows)
                    {
                        T_MAE_WWSS_SERVICE o_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE();
                        o_MAE_WWSS_SERVICE.XID_WWSS_SERVICE = CShrapEncryption.EncryptString(dr1["ID_WWSS_SERVICE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_WWSS_SERVICE.DESCRIPCION = dr1["DESCRIPCION"].ToString().Trim();
                        o_MAE_WWSS_SERVICE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_ESTADO"].ToString().Trim()));
                        L_MAE_WWSS_SERVICE.Add(o_MAE_WWSS_SERVICE);
                    }

                    o_GENM_ACCESO_WWSS_SERVICE.l_MAE_WWSS_SERVICE = L_MAE_WWSS_SERVICE;

                    return o_GENM_ACCESO_WWSS_SERVICE;
                }
            }
        }


        //ACTUALIZAMOS ACCESOS
        public Dictionary<string, object> PRD_UPDATE_ACCESOS_USUARIO(T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE, XElement xEleService)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ACCESO_WWSS_SERVICE.PRD_UPDATE_ACCESOS_USUARIO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_xEleService", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleService.ToString();
                    cmd.Parameters.Add("In_Id_Acceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_ACCESO_WWSS_SERVICE.XID_ACCESO_WWSS_SERVICE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_ACCESO_WWSS_SERVICE.XID_USUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_ACCESO_WWSS_SERVICE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_ACCESO_WWSS_SERVICE.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());
                    return result;
                }
            }
        }

        //DISABLED ACCESO
        public Dictionary<string, object> PRD_DISABLED_ACCESO(T_GENM_ACCESO_WWSS_SERVICE obj)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ACCESO_WWSS_SERVICE.PRD_DESHABILITAR_USUARIO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Acceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj.XID_ACCESO_WWSS_SERVICE.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = obj.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());
                    return result;
                }
            }
        }
        

    }
}

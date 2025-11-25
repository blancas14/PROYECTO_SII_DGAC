using AccesoDatos.Base;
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
    public class T_GENM_TIPO_PARTICIPACION_DA : BaseConexion
    {
        public List<T_GENM_TIPO_PARTICIPACION> PRD_SEL_PAG_TIPO_PARTICIPACION(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SEL_PAG_TIPO_PARTICIPACION", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Participacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_PARTICIPACION> l_T_GENM_TIPO_PARTICIPACION = new List<T_GENM_TIPO_PARTICIPACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_PARTICIPACION o_T_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION();
                        o_T_GENM_TIPO_PARTICIPACION.XID_TIPO_PARTICIPACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PARTICIPACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_TIPO_PARTICIPACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_TIPO_PARTICIPACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_TIPO_PARTICIPACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_T_GENM_TIPO_PARTICIPACION.Add(o_T_GENM_TIPO_PARTICIPACION);
                    }

                    cn.Close();
                    return l_T_GENM_TIPO_PARTICIPACION;
                }
            }
        }

        public T_GENM_TIPO_PARTICIPACION PRD_DET_TIPO_PARTICIPA(T_GENM_TIPO_PARTICIPACION o_GENM_TIPO_PARTICIPACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DET_TIPO_PARTICIPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Participacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_TIPO_PARTICIPACION.XID_TIPO_PARTICIPACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Titulo_Profesional", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TIPO_PARTICIPACION obj_GENM_TIPO_PARTICIPACION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION();
                        obj_GENM_TIPO_PARTICIPACION.ID_TIPO_PARTICIPACION = 0;
                        obj_GENM_TIPO_PARTICIPACION.XID_TIPO_PARTICIPACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PARTICIPACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_TIPO_PARTICIPACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_GENM_TIPO_PARTICIPACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_GENM_TIPO_PARTICIPACION;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_TIPO_PARTICIPA(T_GENM_TIPO_PARTICIPACION o_TGENM_TIPO_PARTICIPACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_TIPO_PARTICIPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TIPO_PARTICIPACION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_PARTICIPACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_PARTICIPACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_PARTICIPACION.FEC_REG;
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

        public Dictionary<string, object> PRD_UPDATE_TIPO_PARTICIPA(T_GENM_TIPO_PARTICIPACION o_TGENM_TIPO_PARTICIPACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_TIPO_PARTICIPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Participacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TIPO_PARTICIPACION.XID_TIPO_PARTICIPACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TIPO_PARTICIPACION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_PARTICIPACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_PARTICIPACION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_PARTICIPACION.FEC_ACT;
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

    }
}

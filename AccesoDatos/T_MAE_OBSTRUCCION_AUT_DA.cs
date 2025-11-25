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
    public class T_MAE_OBSTRUCCION_AUT_DA : BaseConexion
    {

        /// <summary>
        /// Pagina tipo de obstruccion
        /// </summary>
        /// <param name="DESCRIPCION"></param>
        /// <param name="NumPag"></param>
        /// <param name="CantRegxPag"></param>
        /// <returns></returns>
        public List<T_MAE_OBSTRUCCION_AUT> PRD_SEL_PAG_TIPO_OBSTRUC_AUT(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 1)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_SEL_PAG_TIPO_OBSTRUC_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Obstruccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_OBSTRUCCION_AUT> l_MAE_OBSTRUCCION_AUT = new List<T_MAE_OBSTRUCCION_AUT>();
                    T_MAE_OBSTRUCCION_AUT o_T_MAE_OBSTRUCCION_AUT = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_OBSTRUCCION_AUT = new T_MAE_OBSTRUCCION_AUT();
                        o_T_MAE_OBSTRUCCION_AUT.XID_OBSTRUCCION_AUT = CShrapEncryption.EncryptString(dr["ID_OBSTRUCCION_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_OBSTRUCCION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_OBSTRUCCION_AUT.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_OBSTRUCCION_AUT.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_OBSTRUCCION_AUT.Add(o_T_MAE_OBSTRUCCION_AUT);
                    }

                    cn.Close();
                    return l_MAE_OBSTRUCCION_AUT;
                }
            }
        }

        /// <summary>
        /// Devuelve el detalle de la obstruccion
        /// </summary>
        /// <param name="o_MAE_SUPERFICIE_AUT"></param>
        /// <returns></returns>
        public T_MAE_OBSTRUCCION_AUT PRD_DET_OBSTRUCCION_AUT(T_MAE_OBSTRUCCION_AUT o_MAE_SUPERFICIE_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_DET_OBSTRUCCION_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoObstruccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_SUPERFICIE_AUT.XID_OBSTRUCCION_AUT.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_TipoObstruccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_OBSTRUCCION_AUT obj_TMAE_OBSTRUCCION_AUT = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_OBSTRUCCION_AUT = new T_MAE_OBSTRUCCION_AUT();
                        obj_TMAE_OBSTRUCCION_AUT.ID_OBSTRUCCION_AUT = 0;
                        obj_TMAE_OBSTRUCCION_AUT.XID_OBSTRUCCION_AUT = CShrapEncryption.EncryptString(dr["ID_OBSTRUCCION_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_OBSTRUCCION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_OBSTRUCCION_AUT.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_OBSTRUCCION_AUT;

                }
            }
        }

        /// <summary>
        /// Inserta un nuevo tipo de obstruccion
        /// </summary>
        /// <param name="o_TMAE_OBSTRUCCION_AUT"></param>
        /// <returns></returns>
        public Dictionary<string, object> PRD_INSERT_TIPO_OBSTRUC_AUT(T_MAE_OBSTRUCCION_AUT o_TMAE_OBSTRUCCION_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERT_TIPO_OBSTRUC_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_OBSTRUCCION_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /// <summary>
        /// Actualiza el tipo de obstruccion
        /// </summary>
        /// <param name="o_TMAE_OBSTRUCCION_AUT"></param>
        /// <returns></returns>
        public Dictionary<string, object> PRD_ACTUALIZA_TIPO_OBSTRUC_AUT(T_MAE_OBSTRUCCION_AUT o_TMAE_OBSTRUCCION_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_ACTUALIZA_TIPO_OBSTRUC_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoObstruccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_OBSTRUCCION_AUT.XID_OBSTRUCCION_AUT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_OBSTRUCCION_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_OBSTRUCCION_AUT.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }


    }
}

using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TIPO_ESTADO_CIVIL_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar el tipo de estado civil*/
        public List<T_MAE_TIPO_ESTADO_CIVIL> prd_pagina_tipo_estado_civil(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_tipo_estado_civil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipoestadocivil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ESTADO_CIVIL> l_MAE_TIPO_ESTADO_CIVIL = new List<T_MAE_TIPO_ESTADO_CIVIL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ESTADO_CIVIL o_TMAE_TIPOESTADOCIVIL = new T_MAE_TIPO_ESTADO_CIVIL();
                        o_TMAE_TIPOESTADOCIVIL.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOESTADOCIVIL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOESTADOCIVIL.ID_TIPO_ESTADO_CIVIL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ESTADO_CIVIL"]);
                        o_TMAE_TIPOESTADOCIVIL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPOESTADOCIVIL.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());

                        //PARA LOS CONTACTOS
                        o_TMAE_TIPOESTADOCIVIL.XID_CESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_MAE_TIPO_ESTADO_CIVIL.Add(o_TMAE_TIPOESTADOCIVIL);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ESTADO_CIVIL;

                }
            }

        }
        /*Permite listar el tipo de estado civil según el tipo de estado civil*/
        public T_MAE_TIPO_ESTADO_CIVIL prd_detalle_tipo_estado_civil(T_MAE_TIPO_ESTADO_CIVIL o_TMAE_TIPOESTADOCIVIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_tipo_estado_civil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipoestadocivil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOESTADOCIVIL.XTIPOESTADOCIVIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipoestadocivil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_ESTADO_CIVIL obj_TMAE_TIPOESTADOCIVIL = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPOESTADOCIVIL = new T_MAE_TIPO_ESTADO_CIVIL();
                        obj_TMAE_TIPOESTADOCIVIL.ID_TIPO_ESTADO_CIVIL = 0;
                        obj_TMAE_TIPOESTADOCIVIL.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPOESTADOCIVIL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPOESTADOCIVIL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPOESTADOCIVIL;

                }
            }
        }
        /*Permite insertar el tipo de estado civil*/
        public Dictionary<string, object> prd_inserta_tipo_estado_civil(T_MAE_TIPO_ESTADO_CIVIL o_TMAE_TIPOESTADOCIVIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_tipo_estado_civil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOESTADOCIVIL.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.FEC_ACT;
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
        /*Permite actualizar el tipo de estado civil*/
        public Dictionary<string, object> prd_actualiza_tipo_estado_civil(T_MAE_TIPO_ESTADO_CIVIL o_TMAE_TIPOESTADOCIVIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_tipo_est_civil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipoestadocivil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOESTADOCIVIL.XTIPOESTADOCIVIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOESTADOCIVIL.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOESTADOCIVIL.FEC_ACT;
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

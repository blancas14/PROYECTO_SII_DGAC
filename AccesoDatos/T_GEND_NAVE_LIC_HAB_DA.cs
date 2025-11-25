using AccesoDatos.Base;
using Entidades;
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
    public class T_GEND_NAVE_LIC_HAB_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_LICENCIA> prd_sel_tip_fun_tip_lic(string Id_Tipo_Funcion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_tip_fun_tip_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Tipo_Funcion.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tip_Func_Licen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LICENCIA obj_TMAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        obj_TMAE_TIPO_LICENCIA.ID_TIPO_LICENCIA = 0;
                        obj_TMAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_LICENCIA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        obj_TMAE_TIPO_LICENCIA.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();                        
                        l_MAE_TIPO_LICENCIA.Add(obj_TMAE_TIPO_LICENCIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LICENCIA;

                }
            }
        }

        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_tip_lic_tip_hab(string Id_Tipo_Licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_tip_lic_tip_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Tipo_Licencia.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tip_Func_Licen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_HABILITACION_LIC> l_MAE_TIPO_HABILITACION_LIC = new List<T_MAE_TIPO_HABILITACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_HABILITACION_LIC obj_TMAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC();
                        obj_TMAE_TIPO_HABILITACION_LIC.ID_TIPO_HABILITACION_LIC = 0;
                        obj_TMAE_TIPO_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        obj_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();
                        l_MAE_TIPO_HABILITACION_LIC.Add(obj_TMAE_TIPO_HABILITACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_HABILITACION_LIC;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_nave_lic_hab(T_GEND_NAVE_LIC_HAB o_T_GEND_NAVE_LIC_HAB)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_nave_lic_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_TIPO_AERONAVE_MODELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Tripulacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_TIPO_TRIPULACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Habilitacion_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_TIPO_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_NAVE_LIC_HAB.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_NAVE_LIC_HAB.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_NAVE_LIC_HAB.FEC_REG;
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

        public Dictionary<string, object> prd_actualiza_nave_lic_hab(T_GEND_NAVE_LIC_HAB o_T_GEND_NAVE_LIC_HAB)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_actualiza_nave_lic_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Nave_Lic_Hab", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_NAVE_LIC_HAB, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_TIPO_AERONAVE_MODELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Tripulacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_TIPO_TRIPULACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Habilitacion_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_TIPO_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_NAVE_LIC_HAB.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_NAVE_LIC_HAB.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_NAVE_LIC_HAB.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GEND_NAVE_LIC_HAB> prd_sel_pag_nave_lic_hab(string Id_Tipo_Aeronave_Modelo, int NumPag = 1, int CantRegxPag = 5)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_pag_nave_lic_hab", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Tipo_Aeronave_Modelo.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Nave_Lic_Hab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_NAVE_LIC_HAB> l_T_GEND_NAVE_LIC_HAB = new List<T_GEND_NAVE_LIC_HAB>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_NAVE_LIC_HAB o_T_GEND_NAVE_LIC_HAB = new T_GEND_NAVE_LIC_HAB();
                        o_T_GEND_NAVE_LIC_HAB.XID_NAVE_LIC_HAB = CShrapEncryption.EncryptString(dr["ID_NAVE_LIC_HAB"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_NAVE_LIC_HAB.DES_AERONAVE = dr["DES_TIPO_AERONAVE_MODELO"].ToString().Trim();
                        o_T_GEND_NAVE_LIC_HAB.DES_TIPO_TRIPULACION = dr["DES_TIPO_TRIPULACION"].ToString().Trim();
                        o_T_GEND_NAVE_LIC_HAB.DES_TIPO_LICENCIA = dr["DES_TIPO_LICENCIA"].ToString().Trim();
                        o_T_GEND_NAVE_LIC_HAB.DES_TIPO_HABILITACION = dr["DES_TIPO_HABILITACION"].ToString().Trim();                        
                        o_T_GEND_NAVE_LIC_HAB.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_T_GEND_NAVE_LIC_HAB.Add(o_T_GEND_NAVE_LIC_HAB);
                    }

                    cn.Close();
                    return l_T_GEND_NAVE_LIC_HAB;
                }
            }
        }

        public Dictionary<string, object> prd_actual_flg_nave_lic_hab(T_GEND_NAVE_LIC_HAB o_T_GEND_NAVE_LIC_HAB)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_actual_flg_nave_lic_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Nave_Lic_Hab", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GEND_NAVE_LIC_HAB.XID_NAVE_LIC_HAB, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_NAVE_LIC_HAB.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_NAVE_LIC_HAB.FEC_ACT;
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

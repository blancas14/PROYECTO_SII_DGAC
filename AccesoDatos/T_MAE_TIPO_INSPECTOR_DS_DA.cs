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
    public class T_MAE_TIPO_INSPECTOR_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /* Permite listar los tipos de inspector DS */
        public List<T_MAE_TIPO_INSPECTOR_DS> prd_select_tipo_inspector_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_tipo_inspector_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Tipo_Inspector_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new List<T_MAE_TIPO_INSPECTOR_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS();
                        o_TMAE_TIPO_INSPECTOR_DS.XTIPO_INSPECTOR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_INSPECTOR_DS.XCOORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_INSPECTOR_DS.Add(o_TMAE_TIPO_INSPECTOR_DS);
                    }

                    cn.Close();
                    return l_MAE_TIPO_INSPECTOR_DS;
                }
            }
        }

        /* Permite paginar los tipos de inspector DS */
        public List<T_MAE_TIPO_INSPECTOR_DS> prd_sel_pag_tip_inspec_ds(string descripcion, string txtCoordinacion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_tip_inspec_ds", cn))
                {
                    string COORDIANCION = txtCoordinacion.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtCoordinacion.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(COORDIANCION);
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspector_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new List<T_MAE_TIPO_INSPECTOR_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS();
                        o_TMAE_TIPO_INSPECTOR_DS.XTIPO_INSPECTOR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION_CORTA = dr["DESCRIPCION_CORTA"].ToString().Trim();
                        o_TMAE_TIPO_INSPECTOR_DS.DESCOORDTEC = dr["DESCOORDINACION"].ToString().Trim();
                        o_TMAE_TIPO_INSPECTOR_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_INSPECTOR_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_MAE_TIPO_INSPECTOR_DS.Add(o_TMAE_TIPO_INSPECTOR_DS);
                    }

                    cn.Close();
                    return l_MAE_TIPO_INSPECTOR_DS;

                }
            }

        }

        /*Permite listar los tipos de inspector  DS por el identificador propio de los tipos de inspector  DS*/
        public T_MAE_TIPO_INSPECTOR_DS prd_det_tip_inspec_ds(T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_det_tip_inspec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_INSPECTOR_DS.XTIPO_INSPECTOR_DS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspector_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_INSPECTOR_DS obj_TMAE_TIPO_INSPECTOR_DS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS();
                        obj_TMAE_TIPO_INSPECTOR_DS.ID_TIPO_INSPECTOR_DS = 0;
                        obj_TMAE_TIPO_INSPECTOR_DS.XTIPO_INSPECTOR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION_CORTA = dr["DESCRIPCION_CORTA"].ToString().Trim();
                        obj_TMAE_TIPO_INSPECTOR_DS.XCOORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_INSPECTOR_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_INSPECTOR_DS;

                }
            }
        }


        /*Permite insertar tipos de inspector DS*/
        public Dictionary<string, object> prd_inserta_tip_inspec_ds(T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_tip_inspec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Corta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION_CORTA.ToUpper();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_INSPECTOR_DS.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_INSPECTOR_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.FEC_ACT;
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

        /*Permite actualizar tipos de inspector DS*/
        public Dictionary<string, object> prd_actualiza_tip_inspec_ds(T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_tip_inspec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_INSPECTOR_DS.XTIPO_INSPECTOR_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Corta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION_CORTA.ToUpper();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_INSPECTOR_DS.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_INSPECTOR_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_INSPECTOR_DS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite listar el tipo inspector ds x coordinacion tecnica*/
        public List<T_MAE_TIPO_INSPECTOR_DS> prd_sel_tip_inspec_cordtec_ds(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_tip_inspec_cordtec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordina_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspector_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECTOR_DS> l_MAE_TIPO_INSPECTOR_DS = new List<T_MAE_TIPO_INSPECTOR_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS = new T_MAE_TIPO_INSPECTOR_DS();
                        o_TMAE_TIPO_INSPECTOR_DS.XTIPO_INSPECTOR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_INSPECTOR_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_INSPECTOR_DS.Add(o_TMAE_TIPO_INSPECTOR_DS);
                    }

                    cn.Close();
                    return l_MAE_TIPO_INSPECTOR_DS;
                }
            }
        }

    }
}

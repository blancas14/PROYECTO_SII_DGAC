using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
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
    public class T_MAE_TIPO_MODELO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los tipos de modelos*/
        public List<T_MAE_TIPO_MODELO_PA> prd_pagina_tipo_modelo_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_tip_mod_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipomodelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_MODELO_PA> l_MAE_TIPO_MODELO_PA = new List<T_MAE_TIPO_MODELO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MODELO_PA o_TMAE_TIPO_MODELO_PA = new T_MAE_TIPO_MODELO_PA();
                        o_TMAE_TIPO_MODELO_PA.XTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_MODELO_PA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_MODELO_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_MODELO_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_MAE_TIPO_MODELO_PA.Add(o_TMAE_TIPO_MODELO_PA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_MODELO_PA;

                }
            }

        }

        /*Permite listar los tipos de modelos*/
        public List<T_MAE_TIPO_MODELO_PA> prd_select_tipo_modelo_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_tip_mod_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipomodelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_MODELO_PA> l_MAE_TIPO_MODELO_PA = new List<T_MAE_TIPO_MODELO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MODELO_PA o_TMAE_TIPO_MODELO_PA = new T_MAE_TIPO_MODELO_PA();
                        o_TMAE_TIPO_MODELO_PA.XTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_MODELO_PA.ID_TIPO_MODELO_PA = Convert.ToInt32(dr["ID_TIPO_MODELO_PA"].ToString().Trim());
                        o_TMAE_TIPO_MODELO_PA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_MODELO_PA.Add(o_TMAE_TIPO_MODELO_PA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_MODELO_PA;
                }
            }
        }

        /*Permite listar los tipos de modelos por el identificador propio del tipo de modelo*/
        public T_MAE_TIPO_MODELO_PA prd_detalle_tipo_modelo_pa(T_MAE_TIPO_MODELO_PA o_TMAE_TIPO_MODELO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_tip_mod_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipomodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_MODELO_PA.XTIPOMODELOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipomodelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_MODELO_PA obj_TMAE_TIPOMODELOPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPOMODELOPA = new T_MAE_TIPO_MODELO_PA();
                        obj_TMAE_TIPOMODELOPA.ID_TIPO_MODELO_PA = 0;
                        obj_TMAE_TIPOMODELOPA.XTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPOMODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPOMODELOPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPOMODELOPA;

                }
            }
        }

        /*Permite listar los  modelos de tipo aeronave por el identificador del fabricante y tipo aeronave*/
        public List<T_MAE_TIPO_MODELO_PA> prd_sel_det_mod_tip_aer_pa(string XTIPOMODELOPA,string XFABRICANTE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_det_mod_tip_aer_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdModeloTipoAeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XTIPOMODELOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdFabricante", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XFABRICANTE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_ModeloTipoAeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TIPO_MODELO_PA> l_TMAE_TIPOMODELOPA = new List<T_MAE_TIPO_MODELO_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MODELO_PA obj_TMAE_TIPOMODELOPA = new T_MAE_TIPO_MODELO_PA();
                        obj_TMAE_TIPOMODELOPA.ID_TIPO_MODELO_PA = 0;
                        obj_TMAE_TIPOMODELOPA.XTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPOMODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_TMAE_TIPOMODELOPA.Add(obj_TMAE_TIPOMODELOPA);

                    }

                    cn.Close();
                    return l_TMAE_TIPOMODELOPA;

                }
            }
        }

        /*Permite insertar los tipos de modelos*/
        public Dictionary<string, object> prd_inserta_tipo_modelo_pa(T_MAE_TIPO_MODELO_PA o_TMAE_TIPO_MODELO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_tip_mod_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_MODELO_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.FEC_ACT;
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
        /*Permite actualizar los tipos de modelos*/
        public Dictionary<string, object> prd_actualiza_tipo_modelo_pa(T_MAE_TIPO_MODELO_PA o_TMAE_TIPO_MODELO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_tip_mod_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipomodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_MODELO_PA.XTIPOMODELOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_MODELO_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_MODELO_PA.FEC_ACT;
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



        public List<BEAutocomplete> prd_BuscaTipomodelo(string Filtro, string _t_modelo, string _fabricante)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_BuscaTipomodelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_t_modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = _t_modelo.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(_t_modelo,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = _fabricante.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(_fabricante, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_TipoModelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_MODELO_PA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_GENM_MODELO_PA = new BEAutocomplete();
                        o_GENM_MODELO_PA.value = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_MODELO_PA.label = dr["DESCRIPCION"].ToString().Trim();
                        l_TGENM_MODELO_PA.Add(o_GENM_MODELO_PA);
                    }

                    cn.Close();
                    return l_TGENM_MODELO_PA;
                }
            }
        }
        public List<BEAutocomplete> prd_search_Tipomodelo(string Filtro, string _t_modelo, string _fabricante)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_search_Tipomodelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_t_modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = _t_modelo.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(_t_modelo, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = _fabricante.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(_fabricante, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_TipoModelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_MODELO_PA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_GENM_MODELO_PA = new BEAutocomplete();
                        o_GENM_MODELO_PA.value = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_MODELO_PA.label = dr["DESCRIPCION"].ToString().Trim();
                        l_TGENM_MODELO_PA.Add(o_GENM_MODELO_PA);
                    }

                    cn.Close();
                    return l_TGENM_MODELO_PA;
                }
            }
        }
        public List<T_MAE_TIPO_MODELO_PA> prd_sel_det_mod_tip_aer(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_sel_det_mod_tip_aer", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Modelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TIPO_MODELO_PA> l_TMAE_TIPOMODELOPA = new List<T_MAE_TIPO_MODELO_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MODELO_PA obj_TMAE_TIPOMODELOPA = new T_MAE_TIPO_MODELO_PA();
                        obj_TMAE_TIPOMODELOPA.ID_TIPO_MODELO_PA = 0;
                        obj_TMAE_TIPOMODELOPA.XTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPOMODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_TMAE_TIPOMODELOPA.Add(obj_TMAE_TIPOMODELOPA);

                    }

                    cn.Close();
                    return l_TMAE_TIPOMODELOPA;

                }
            }
        }
    }
}

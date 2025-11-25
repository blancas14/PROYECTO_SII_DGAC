using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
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
    public class T_MAE_MODELO_TIPO_AERONAVE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar el modelo del tipo de aeronave*/
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> prd_pagina_mod_tip_aer_pa(string Filtro_Descripcion, string Filtro_Tipo_Aeronave, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_mod_tip_aer_pa", cn))
                {
                    string DATO = Filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(DATO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_ModeloTipoAeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> l_MAE_MODELOTIPOAERONAVEPA = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELOTIPOAERONAVEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_MODELOTIPOAERONAVEPA.DESTIPOAERONAVEPA = dr["DESTIPOAERONAVEPA"].ToString().Trim();
                        o_TMAE_MODELOTIPOAERONAVEPA.XTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELOTIPOAERONAVEPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_MODELOTIPOAERONAVEPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_MODELOTIPOAERONAVEPA.Add(o_TMAE_MODELOTIPOAERONAVEPA);
                    }

                    cn.Close();
                    return l_MAE_MODELOTIPOAERONAVEPA;
                }
            }
        }

        /*Permite paginar el modelo del tipo de aeronave de pa*/
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> prd_pagina_new_mod_tip_aer_pa(string Filtro_Descripcion, string Filtro_Tipo_Aeronave, string Filtro_Fabricante, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_new_mod_tip_aer_pa", cn))
                {
                    string TIPOAERONAVE = Filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string FABRICANTE = Filtro_Fabricante.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Fabricante.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVE);
                    cmd.Parameters.Add("In_Filtro_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(FABRICANTE);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_ModeloTipoAeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> l_MAE_MODELOTIPOAERONAVEPA = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELOTIPOAERONAVEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_MODELOTIPOAERONAVEPA.DESTIPOAERONAVEPA = dr["DESTIPOAERONAVEPA"].ToString().Trim();
                        o_TMAE_MODELOTIPOAERONAVEPA.XTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELOTIPOAERONAVEPA.DESFABRICANTEPA = dr["DESCRIPCIONFABRICANTE"].ToString().Trim();
                        o_TMAE_MODELOTIPOAERONAVEPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TMAE_MODELOTIPOAERONAVEPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_MODELOTIPOAERONAVEPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_MODELOTIPOAERONAVEPA.Add(o_TMAE_MODELOTIPOAERONAVEPA);
                    }

                    cn.Close();
                    return l_MAE_MODELOTIPOAERONAVEPA;
                }
            }
        }

        /*Permite listar el modelo del tipo de aeronave*/
        public T_MAE_MODELO_TIPO_AERONAVE_PA prd_detalle_mod_tip_aer_pa(T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_mod_tip_aer_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdModeloTipoAeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_ModeloTipoAeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_MODELO_TIPO_AERONAVE_PA obj_TMAE_MODELOTIPOAERONAVEPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_MODELOTIPOAERONAVEPA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        obj_TMAE_MODELOTIPOAERONAVEPA.ID_MODELO_TIPO_AERONAVE_PA = 0;
                        obj_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MODELOTIPOAERONAVEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_MODELOTIPOAERONAVEPA.XTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MODELOTIPOAERONAVEPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MODELOTIPOAERONAVEPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_MODELOTIPOAERONAVEPA;

                }
            }
        }

        /*Permite insertar el modelo del tipo de aeronave*/
        public Dictionary<string, object> prd_inserta_mod_tip_aer_pa(T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_mod_tip_aer_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_MODELOTIPOAERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("In_IdTipAeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MODELOTIPOAERONAVEPA.XTIPOAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdFabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MODELOTIPOAERONAVEPA.XFABRICANTEPA, VariablesWeb.AuthKey);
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

        /*Permite actualizar el modelo del tipo de aeronave*/
        public Dictionary<string, object> prd_actualiza_mod_tip_aer_pa(T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_mod_tip_aer_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdModeloTipoAeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_MODELOTIPOAERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MODELOTIPOAERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("In_IdTipAeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MODELOTIPOAERONAVEPA.XTIPOAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdFabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MODELOTIPOAERONAVEPA.XFABRICANTEPA, VariablesWeb.AuthKey);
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

        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> prd_sel_modelo_tip_aeroanve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_modelo_tip_aeroanve", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Modelo_Tipo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> l_MAE_MODELO_TIPO_AERONAVE_PA = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TMAE_MODELO_TIPO_AERONAVE_PA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELO_TIPO_AERONAVE_PA.DESCRIPCION = dr["DESC_MODELO_TIPO_AERONAVE"].ToString().Trim();
                        o_TMAE_MODELO_TIPO_AERONAVE_PA.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim());
                        l_MAE_MODELO_TIPO_AERONAVE_PA.Add(o_TMAE_MODELO_TIPO_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_MAE_MODELO_TIPO_AERONAVE_PA;
                }
            }
        }

        public List<string> prd_sel_tp_aero_mod_tip_mod_pa(string Id_Tipo_Aero_Modelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_tp_aero_mod_tip_mod_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Aero_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Tipo_Aero_Modelo, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tp_Aero_Mod_Tip_Mod_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<string> XIDTIPOAERONAVEMODELO = new List<string>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TMAE_MODELO_TIPO_AERONAVE_PA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        XIDTIPOAERONAVEMODELO.Add(o_TMAE_MODELO_TIPO_AERONAVE_PA.XMODELOTIPOAERONAVEPA);
                    }

                    cn.Close();
                    return XIDTIPOAERONAVEMODELO;
                }
            }
        }

        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> prd_Pag_ModeloTipoAeronavePA(string Filtro_Descripcion, string objTipoAeronave, string Filtro_Fabricante, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_Pag_ModeloTipoAeronavePA", cn))
                {
                    string MODELO = objTipoAeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objTipoAeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string FABRICANTE = Filtro_Fabricante.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Fabricante.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(MODELO);
                    cmd.Parameters.Add("In_Filtro_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(FABRICANTE);
                    cmd.Parameters.Add("Out_Cur_ModeloTipoAeronavePA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> l_MAE_MODELO_TIPO_AERONAVE_PA = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELOTIPOAERONAVEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_MODELOTIPOAERONAVEPA.DESTIPOAERONAVEPA = dr["DESTIPOAERONAVEPA"].ToString().Trim();
                        o_TMAE_MODELOTIPOAERONAVEPA.XTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELOTIPOAERONAVEPA.DESFABRICANTEPA = dr["DESCRIPCIONFABRICANTE"].ToString().Trim();
                        o_TMAE_MODELOTIPOAERONAVEPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELOTIPOAERONAVEPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_MODELOTIPOAERONAVEPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_MAE_MODELO_TIPO_AERONAVE_PA.Add(o_TMAE_MODELOTIPOAERONAVEPA);
                    }

                    cn.Close();
                    return l_MAE_MODELO_TIPO_AERONAVE_PA;
                }
            }
        }

        public List<BEAutocomplete> prd_BuscaTipomodeloAeronavePA(string Filtro, string _t_aeronave, string _fabricante)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_BuscaTipomodeloAeronavePA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_t_modeloAeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = _t_aeronave.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(_t_aeronave, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = _fabricante.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(_fabricante, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_TipoModeloAeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_MODELO_PA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_GENM_MODELO_PA = new BEAutocomplete();
                        o_GENM_MODELO_PA.value = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_MODELO_PA.label = dr["DESCRIPCION"].ToString().Trim();
                        l_TGENM_MODELO_PA.Add(o_GENM_MODELO_PA);
                    }

                    cn.Close();
                    return l_TGENM_MODELO_PA;
                }
            }
        }

        public T_MAE_MODELO_TIPO_AERONAVE_PA prd_det_mod_tip_aer_pa(T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_det_mod_tip_aer_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdModeloTipoAeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_ModeloTipoAeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_MODELO_TIPO_AERONAVE_PA obj_TMAE_MODELOTIPOAERONAVEPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_MODELOTIPOAERONAVEPA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        obj_TMAE_MODELOTIPOAERONAVEPA.ID_MODELO_TIPO_AERONAVE_PA = 0;
                        obj_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MODELOTIPOAERONAVEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_MODELOTIPOAERONAVEPA.XTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MODELOTIPOAERONAVEPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_MODELOTIPOAERONAVEPA.ID_TIPO_MODELO_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_MODELO_PA"]);
                        obj_TMAE_MODELOTIPOAERONAVEPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_MODELOTIPOAERONAVEPA;

                }
            }
        }

        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> Prd_Obtener_Info_Tipo_Aeronave(string Usuario_SIIDGAC, string idioma)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_GET_INFO_TIPO_AERONAVE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = Usuario_SIIDGAC.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> l_MAE_MODELO_TIPO_AERONAVE_PA = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TMAE_MODELO_TIPO_AERONAVE_PA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_MODELO_TIPO_AERONAVE_PA.DESCRIPCION = dr["MODELO_TIPO_AERONAVE_PA"].ToString().Trim();
                        l_MAE_MODELO_TIPO_AERONAVE_PA.Add(o_TMAE_MODELO_TIPO_AERONAVE_PA);
                    }

                    if (l_MAE_MODELO_TIPO_AERONAVE_PA.Count == 0)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TMAE_MODELO_TIPO_AERONAVE_PA.XMODELOTIPOAERONAVEPA = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        
                        if(idioma == "EN")
                            o_TMAE_MODELO_TIPO_AERONAVE_PA.DESCRIPCION = "The user entered in the Operator Data section does not exist, correct the name and try again.";
                        else
                            o_TMAE_MODELO_TIPO_AERONAVE_PA.DESCRIPCION = "El usuario ingresado en la sección Datos del Operador no existe, corrija el nombre y vuelva a intentarlo.";
                        
                        l_MAE_MODELO_TIPO_AERONAVE_PA.Add(o_TMAE_MODELO_TIPO_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_MAE_MODELO_TIPO_AERONAVE_PA;
                }
            }
        }
    }
}

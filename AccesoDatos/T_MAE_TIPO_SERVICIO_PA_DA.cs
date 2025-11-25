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
    public class T_MAE_TIPO_SERVICIO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los tipos de servicio*/
        public List<T_MAE_TIPO_SERVICIO_PA> prd_pagina_tipo_servicio_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_tip_ser_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tiposerviciopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_SERVICIO_PA> l_MAE_TIPOSERVICIOPA = new List<T_MAE_TIPO_SERVICIO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA = new T_MAE_TIPO_SERVICIO_PA();
                        o_TMAE_TIPOSERVICIOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOSERVICIOPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPOSERVICIOPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        o_TMAE_TIPOSERVICIOPA.XTIPOSERVICIOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPOSERVICIOPA.Add(o_TMAE_TIPOSERVICIOPA);
                    }

                    cn.Close();
                    return l_MAE_TIPOSERVICIOPA;
                }
            }
        }
        /*Permite listar los tipos de servicio*/
        public List<T_MAE_TIPO_SERVICIO_PA> prd_select_tipo_servicio_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_tip_ser_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tiposerviciopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_SERVICIO_PA> l_MAE_TIPOSERVICIOPA = new List<T_MAE_TIPO_SERVICIO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA = new T_MAE_TIPO_SERVICIO_PA();
                        o_TMAE_TIPOSERVICIOPA.XTIPOSERVICIOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOSERVICIOPA.ID_TIPO_SERVICIO_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SERVICIO_PA"]);
                        o_TMAE_TIPOSERVICIOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPOSERVICIOPA.Add(o_TMAE_TIPOSERVICIOPA);
                    }

                    cn.Close();
                    return l_MAE_TIPOSERVICIOPA;
                }
            }
        }

        /*Permite listar los tipos de servicio por el identificador propio del tipo de servicio*/
        public T_MAE_TIPO_SERVICIO_PA prd_detalle_tipo_servicio_pa(T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_tip_ser_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTiposerviciopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOSERVICIOPA.XTIPOSERVICIOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tiposerviciopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_SERVICIO_PA obj_TMAE_TIPOSERVICIOPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPOSERVICIOPA = new T_MAE_TIPO_SERVICIO_PA();
                        obj_TMAE_TIPOSERVICIOPA.ID_TIPO_SERVICIO_PA = 0;
                        obj_TMAE_TIPOSERVICIOPA.XTIPOSERVICIOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPOSERVICIOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPOSERVICIOPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPOSERVICIOPA;
                }
            }
        }

        /*Permite insertar los tipos de servicio*/
        public Dictionary<string, object> prd_inserta_tipo_servicio_pa(T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_tip_ser_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOSERVICIOPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.FEC_ACT;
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

        /*Permite actualizar los tipos de servicio*/
        public Dictionary<string, object> prd_actualiza_tipo_servicio_pa(T_MAE_TIPO_SERVICIO_PA o_TMAE_TIPOSERVICIOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_tip_ser_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTiposerviciopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOSERVICIOPA.XTIPOSERVICIOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOSERVICIOPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOSERVICIOPA.FEC_ACT;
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

        public List<BEAutocomplete> prd_BuscaTipoServicio(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_BuscaTipoServicio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_TipoServicio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_MODELO_PA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_GENM_MODELO_PA = new BEAutocomplete();
                        o_GENM_MODELO_PA.value = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_MODELO_PA.label = dr["DESCRIPCION"].ToString().Trim();
                        l_TGENM_MODELO_PA.Add(o_GENM_MODELO_PA);
                    }

                    cn.Close();
                    return l_TGENM_MODELO_PA;
                }
            }
        }

        public Dictionary<string, object> prd_UpdateTipoServicio(T_MAE_TIPO_SERVICIO_PA o_MAE_TIPO_SERVICIO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_Update_TIpoServicioPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_SERVICIO_PA.XID_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_TipoServicio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_SERVICIO_PA.XTIPOSERVICIOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_TIPO_SERVICIO_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_TIPO_SERVICIO_PA.FEC_ACT;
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
        public BEReporteSSP prd_rpt_tipo_servicio(int Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SSP.prd_rpt_tipo_servicio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Servicio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Index);
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReporteSSP o_Reporte = new BEReporteSSP();

                    o_Reporte.o_T_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();

                    List<T_GENM_AERONAVE_PA> l_Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Aeronave.XDESMODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Aeronave.XTIPO_SERVICIO_PA = DataUtil.ObjectToStringTryParse(dr["DESC_SERVICIO"]);
                        o_Aeronave.ROWN = DataUtil.ObjectToIntTryParse(dr["SUBTOTAL"]);
                        o_Aeronave.XCONTREGISTRO = DataUtil.ObjectToStringTryParse(dr["TOTAL"]);
                        l_Aeronave.Add(o_Aeronave);
                    }
                    o_Reporte.o_T_GENM_AERONAVE_PA.listaMatricula = l_Aeronave;

                    cn.Close();

                    return o_Reporte;
                }
            }
        }

    }
}

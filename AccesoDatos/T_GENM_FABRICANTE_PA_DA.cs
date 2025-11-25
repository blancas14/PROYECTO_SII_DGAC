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
    public class T_GENM_FABRICANTE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite paginar al fabricante*/
        public List<T_GENM_FABRICANTE_PA> prd_pagina_fabricante_pa(string objDescripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_fabricante_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDescripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fabricantepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FABRICANTE_PA> l_GENM_FABRICANTEPA = new List<T_GENM_FABRICANTE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA = new T_GENM_FABRICANTE_PA();
                        o_TGENM_FABRICANTEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_FABRICANTEPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_FABRICANTEPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        o_TGENM_FABRICANTEPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_FABRICANTEPA.Add(o_TGENM_FABRICANTEPA);
                    }

                    cn.Close();
                    return l_GENM_FABRICANTEPA;
                }
            }
        }
        /*Permite listar al fabricante*/
        public List<T_GENM_FABRICANTE_PA> prd_select_fabricante_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_fabricante_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Fabricantepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FABRICANTE_PA> l_GENM_FABRICANTEPA = new List<T_GENM_FABRICANTE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA = new T_GENM_FABRICANTE_PA();
                        o_TGENM_FABRICANTEPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_FABRICANTEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_FABRICANTEPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_GENM_FABRICANTEPA.Add(o_TGENM_FABRICANTEPA);
                    }

                    cn.Close();
                    return l_GENM_FABRICANTEPA;
                }
            }
        }
        /*Permite paginar al fabricante por el identificador propio del fabricante*/
        public T_GENM_FABRICANTE_PA prd_detalle_fabricante_pa(T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_fabricante_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdFabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_FABRICANTEPA.XFABRICANTEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Fabricantepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_FABRICANTE_PA obj_TGENM_FABRICANTEPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_FABRICANTEPA = new T_GENM_FABRICANTE_PA();
                        obj_TGENM_FABRICANTEPA.ID_FABRICANTE_PA = 0;
                        obj_TGENM_FABRICANTEPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_FABRICANTEPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_FABRICANTEPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_FABRICANTEPA;
                }
            }
        }
        /*Permite insertar al fabricante*/
        public Dictionary<string, object> prd_inserta_fabricante_pa(T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_fabricante_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_FABRICANTEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.FEC_ACT;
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
        /*Permite actualizar al fabricante*/
        public Dictionary<string, object> prd_actualiza_fabricante_pa(T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_fabricante_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdFabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_FABRICANTEPA.XFABRICANTEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_FABRICANTEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FABRICANTEPA.FEC_ACT;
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


        public List<BEAutocomplete> prd_BuscaFabricante(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_BuscaFabricante", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Fabricante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TENM_FABRICANTE_PA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_ENM_FABRICANTE_PA = new BEAutocomplete();
                        o_ENM_FABRICANTE_PA.value = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ENM_FABRICANTE_PA.label = dr["DESCRIPCION"].ToString().Trim();
                        l_TENM_FABRICANTE_PA.Add(o_ENM_FABRICANTE_PA);
                    }

                    cn.Close();
                    return l_TENM_FABRICANTE_PA;
                }
            }
        }

    }
}

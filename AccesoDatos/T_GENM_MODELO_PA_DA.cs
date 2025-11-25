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
    public class T_GENM_MODELO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar el modelo de la aeronave*/
        public List<T_GENM_MODELO_PA> prd_pagina_modelo_pa(string Filtro_Descripcion, string Filtro_Tipo_Modelo, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_modelo_pa", cn))
                {
                    string DATO = Filtro_Tipo_Modelo.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Tipo_Modelo.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Tipo_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(DATO);  
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MODELO_PA> l_GENM_MODELOPA = new List<T_GENM_MODELO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MODELO_PA o_TGENM_MODELOPA = new T_GENM_MODELO_PA();
                        o_TGENM_MODELOPA.XMODELOPA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_MODELOPA.DESTIPMODELPA = dr["DESCRIPCIONTIPMODELPA"].ToString().Trim();
                        o_TGENM_MODELOPA.XIDTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);                       
                        o_TGENM_MODELOPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_MODELOPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_MODELOPA.Add(o_TGENM_MODELOPA);
                    }

                    cn.Close();
                    return l_GENM_MODELOPA;
                }
            }
        }
        /*Permite paginar el modelo de la aeronave v2*/
        public List<T_GENM_MODELO_PA> prd_pagina_new_modelo_pa(string Filtro_Descripcion, string Filtro_Tipo_Modelo, string Filtro_Fabricante, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_new_modelo_pa", cn))
                {
                    string MODELO = Filtro_Tipo_Modelo.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Tipo_Modelo.ToString().Trim(), VariablesWeb.AuthKey);
                    string FABRICANTE = Filtro_Fabricante.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Fabricante.ToString().Trim(), VariablesWeb.AuthKey);
                   
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Tipo_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(MODELO);
                    cmd.Parameters.Add("In_Filtro_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(FABRICANTE);
                    cmd.Parameters.Add("Out_Cur_Modelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MODELO_PA> l_GENM_MODELOPA = new List<T_GENM_MODELO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MODELO_PA o_TGENM_MODELOPA = new T_GENM_MODELO_PA();
                        o_TGENM_MODELOPA.XMODELOPA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_MODELOPA.DESTIPMODELPA = dr["DESCRIPCIONTIPMODELPA"].ToString().Trim();
                        o_TGENM_MODELOPA.XIDTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.DESFABRICANTEPA = dr["DESCRIPCIONFABRICANTE"].ToString().Trim();
                        o_TGENM_MODELOPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_MODELOPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_MODELOPA.Add(o_TGENM_MODELOPA);
                    }

                    cn.Close();
                    return l_GENM_MODELOPA;
                }
            }
        }
        /*Permite listar el modelo de la aeronave*/
        public List<T_GENM_MODELO_PA> prd_select_modelo_pa(int ID_TIPO_MODELO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_modelo_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_MODELO_PA;
                    cmd.Parameters.Add("Out_Cur_Modelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MODELO_PA> l_GENM_MODELOPA = new List<T_GENM_MODELO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MODELO_PA o_TGENM_MODELOPA = new T_GENM_MODELO_PA();
                        o_TGENM_MODELOPA.XMODELOPA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_MODELOPA.XIDTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_MODELOPA.Add(o_TGENM_MODELOPA);
                    }

                    cn.Close();
                    return l_GENM_MODELOPA;
                }
            }
        }
        /*Permite listar el modelo de la aeronave v2*/
        public List<T_GENM_MODELO_PA> prd_select_modelo_all_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_modelo_all_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Modelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MODELO_PA> l_GENM_MODELOPA = new List<T_GENM_MODELO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MODELO_PA o_TGENM_MODELOPA = new T_GENM_MODELO_PA();
                        o_TGENM_MODELOPA.XMODELOPA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_MODELOPA.XIDTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_MODELOPA.Add(o_TGENM_MODELOPA);
                    }

                    cn.Close();
                    return l_GENM_MODELOPA;
                }
            }
        }
        /*Permite listar el modelo de la aeronave por el identificador del modelo de la aeronave*/
        public T_GENM_MODELO_PA prd_detalle_modelo_pa(T_GENM_MODELO_PA o_TGENM_MODELOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_modelo_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdModelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MODELOPA.XMODELOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Modelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_MODELO_PA obj_TGENM_MODELOPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_MODELOPA = new T_GENM_MODELO_PA();
                        obj_TGENM_MODELOPA.ID_MODELO_PA = 0;
                        obj_TGENM_MODELOPA.XMODELOPA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_MODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_MODELOPA.ID_TIPO_MODELO_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_MODELO_PA"]);
                        obj_TGENM_MODELOPA.XIDTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_MODELOPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_MODELOPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_MODELOPA;

                }
            }
        }
        /*Permite insertar el modelo de la aeronave*/
        public Dictionary<string, object> prd_inserta_modelo_pa(T_GENM_MODELO_PA o_TGENM_MODELOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_modelo_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_MODELOPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_MODELOPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MODELOPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_MODELOPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MODELOPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_MODELOPA.FEC_ACT;
                    cmd.Parameters.Add("In_IdTipomodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MODELOPA.XIDTIPOMODELOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdFabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MODELOPA.XFABRICANTEPA, VariablesWeb.AuthKey);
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
        /*Permite actualizar el modelo de la aeronave*/
        public Dictionary<string, object> prd_actualiza_modelo_pa(T_GENM_MODELO_PA o_TGENM_MODELOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_modelo_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdModelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MODELOPA.XMODELOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_MODELOPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_MODELOPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MODELOPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_MODELOPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MODELOPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_MODELOPA.FEC_ACT;
                    cmd.Parameters.Add("In_IdTipomodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MODELOPA.XIDTIPOMODELOPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdFabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MODELOPA.XFABRICANTEPA, VariablesWeb.AuthKey);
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
        public List<T_GENM_MODELO_PA> prd_pag_modelo_pa(string Filtro_Descripcion, string Filtro_Tipo_Modelo, string Filtro_Fabricante, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pag_modelo_pa", cn))
                {
                    string MODELO = Filtro_Tipo_Modelo.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Tipo_Modelo.ToString().Trim(), VariablesWeb.AuthKey);
                    string FABRICANTE = Filtro_Fabricante.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Fabricante.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Tipo_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(MODELO);
                    cmd.Parameters.Add("In_Filtro_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(FABRICANTE);
                    cmd.Parameters.Add("Out_Cur_Modelopa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MODELO_PA> l_GENM_MODELOPA = new List<T_GENM_MODELO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MODELO_PA o_TGENM_MODELOPA = new T_GENM_MODELO_PA();
                        o_TGENM_MODELOPA.XMODELOPA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_MODELOPA.DESTIPMODELPA = dr["DESCRIPCIONTIPMODELPA"].ToString().Trim();
                        o_TGENM_MODELOPA.ID_TIPO_MODELO_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_MODELO_PA"]);
                        o_TGENM_MODELOPA.XIDTIPOMODELOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.DESFABRICANTEPA = dr["DESCRIPCIONFABRICANTE"].ToString().Trim();
                        o_TGENM_MODELOPA.XFABRICANTEPA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MODELOPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_MODELOPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_MODELOPA.Add(o_TGENM_MODELOPA);
                    }

                    cn.Close();
                    return l_GENM_MODELOPA;
                }
            }
        }
        
    }
}

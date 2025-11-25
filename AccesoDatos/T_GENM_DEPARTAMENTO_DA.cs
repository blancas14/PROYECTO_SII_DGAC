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
    public class T_GENM_DEPARTAMENTO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        public List<T_GENM_DEPARTAMENTO> prd_select_departamento()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_departamentos", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Departamentos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DEPARTAMENTO> l_GENM_DEPARTAMENTO = new List<T_GENM_DEPARTAMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_TGENM_DEPARTAMENTO = new T_GENM_DEPARTAMENTO();
                        o_TGENM_DEPARTAMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DEPARTAMENTO.ID_DEPARTAMENTO = DataUtil.ObjectToInt32(dr["ID_DEPARTAMENTO"]);
                        o_TGENM_DEPARTAMENTO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_DEPARTAMENTO.Add(o_TGENM_DEPARTAMENTO);
                    }

                    cn.Close();
                    return l_GENM_DEPARTAMENTO;
                }
            }
        }


        public List<T_GENM_DEPARTAMENTO> prd_pagina_departamento(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_departamento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DEPARTAMENTO> l_GENM_DEPARTAMENTO = new List<T_GENM_DEPARTAMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_TGENM_DEPARTAMENTO = new T_GENM_DEPARTAMENTO();
                        o_TGENM_DEPARTAMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();

                        o_TGENM_DEPARTAMENTO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        //PARA LOS CONTACTOS
                        o_TGENM_DEPARTAMENTO.XID_CDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_GENM_DEPARTAMENTO.Add(o_TGENM_DEPARTAMENTO);
                    }
                    cn.Close();
                    return l_GENM_DEPARTAMENTO;
                }
            }

        }


    }
}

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
    public class T_GENM_DIRECCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_DIRECCION> prd_pagina_Direccion(string Id_Persona)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_direccion_PerNat", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Id_Persona", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona, VariablesWeb.AuthKey); 
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Direccion_PerNat", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                   
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DIRECCION> l_GENM_DIRECCION = new List<T_GENM_DIRECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DIRECCION o_TGENM_DIRECCION = new T_GENM_DIRECCION();
                        o_TGENM_DIRECCION.XID_DIRECCION_PERSONA_NAT = CShrapEncryption.EncryptString(dr["ID_DIRECCION_PERSONA_NAT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCION.TIPO_VIA = dr["TIPO_VIA"].ToString().Trim();
                        o_TGENM_DIRECCION.NOMBRE_VIA = dr["NOMBRE_VIA"].ToString().Trim();
                        o_TGENM_DIRECCION.NRO_PUERTA = dr["NRO_PUERTA"].ToString().Trim();
                        o_TGENM_DIRECCION.PISO = dr["PISO"].ToString().Trim();
                        o_TGENM_DIRECCION.NRO_INTERIOR = dr["NRO_INTERIOR"].ToString().Trim();
                        o_TGENM_DIRECCION.TIPO_HU = dr["TIPO_HU"].ToString().Trim();
                        o_TGENM_DIRECCION.HABILITACION_URBANA = dr["HABILITACION_URBANA"].ToString().Trim();
                        o_TGENM_DIRECCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_DIRECCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        l_GENM_DIRECCION.Add(o_TGENM_DIRECCION);
                    }

                    cn.Close();
                    return l_GENM_DIRECCION;
                }
            }
        }


        public string prd_inserta_Direccion(T_GENM_DIRECCION o_Genm_Direccion)
        {
            string id_direccion= "";
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_direccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Via", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_TIPO_VIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Via", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.NOMBRE_VIA;
                    cmd.Parameters.Add("In_Nro_puerta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.NRO_PUERTA;
                    cmd.Parameters.Add("In_Piso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.PISO;
                    cmd.Parameters.Add("In_Nro_Interior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.NRO_INTERIOR;
                    cmd.Parameters.Add("In_Id_Tipo_Habilitacion_Urbana", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_TIPO_HABILITACION_URBANA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Habilitacion_Urbana", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.HABILITACION_URBANA;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.OBSERVACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Direccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Direccion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Direccion.FEC_ACT;
                    cmd.Parameters.Add("Out_Max_Id", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    id_direccion = DataUtil.ObjectToString(cmd.Parameters[13].Value);
                    cn.Close();
                    return id_direccion;
                }
            }
        }

        public bool prd_actualiza_Direccion(T_GENM_DIRECCION o_Genm_Direccion)
        { 
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_Direccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_DIRECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Via", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_TIPO_VIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Via", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.NOMBRE_VIA;
                    cmd.Parameters.Add("In_Nro_puerta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.NRO_PUERTA;
                    cmd.Parameters.Add("In_Piso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.PISO;
                    cmd.Parameters.Add("In_Nro_Interior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.NRO_INTERIOR;
                    cmd.Parameters.Add("In_Id_Tipo_Habilitacion_Urbana", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_TIPO_HABILITACION_URBANA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Habilitacion_Urbana", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.HABILITACION_URBANA;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Direccion.OBSERVACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Direccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Direccion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Direccion.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();
                    return true;
                }
            }
        }


        public bool prd_inserta_direccion_persona_natural(T_GENM_DIRECCION o_Genm_Direccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_Direccion_PerNat", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_DIRECCION;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_PERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Direccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Direccion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Direccion.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;
                }
            }
        }

        public bool prd_actualiza_direccion_persona_natural(T_GENM_DIRECCION o_Genm_Direccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_Direccion_PerNat", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_PerNat", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_DIRECCION_PERSONA_NAT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_DIRECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_PERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Direccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Direccion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Direccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Direccion.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;
                }
            }
        }

        public T_GENM_DIRECCION prd_detalle_direccion_pernat(T_GENM_DIRECCION o_Genm_Direccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_direccion_pernat", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_PerNat", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Direccion.XID_DIRECCION_PERSONA_NAT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Direccion_PerNat", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DIRECCION obj_Genm_Direccion = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Direccion = new T_GENM_DIRECCION();
                        obj_Genm_Direccion.ID_DIRECCION_PERSONA_NAT = 0;
                        obj_Genm_Direccion.XID_DIRECCION_PERSONA_NAT = CShrapEncryption.EncryptString(dr["ID_DIRECCION_PERSONA_NAT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Direccion.XID_DIRECCION = CShrapEncryption.EncryptString(dr["ID_DIRECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Direccion.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Direccion.XID_TIPO_VIA = CShrapEncryption.EncryptString(dr["ID_TIPO_VIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Direccion.NOMBRE_VIA = dr["NOMBRE_VIA"].ToString().Trim();
                        obj_Genm_Direccion.NRO_PUERTA = dr["NRO_PUERTA"].ToString();
                        obj_Genm_Direccion.PISO = dr["PISO"].ToString();
                        obj_Genm_Direccion.NRO_INTERIOR = dr["NRO_INTERIOR"].ToString();
                        obj_Genm_Direccion.XID_TIPO_HABILITACION_URBANA = CShrapEncryption.EncryptString(dr["ID_TIPO_HAB_URBANA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Direccion.HABILITACION_URBANA = dr["HABILITACION_URBANA"].ToString().Trim();
                        obj_Genm_Direccion.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_Genm_Direccion.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_Genm_Direccion;
                }
            }
        }
    }
}

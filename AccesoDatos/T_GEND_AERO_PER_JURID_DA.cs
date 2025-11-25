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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_AERO_PER_JURID_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        
        public T_GEND_AERO_PER_JURID prd_det_aero_per_jur(T_GEND_AERO_PER_JURID o_TGEND_AERO_PER_JURID)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_det_aero_per_jur", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aero_Per_Jurid", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERO_PER_JURID.XID_AERO_PER_JURID.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Aero_Per_Jurid", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERO_PER_JURID obj_TGEND_AERO_PER_JURID = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_AERO_PER_JURID = new T_GEND_AERO_PER_JURID();
                        obj_TGEND_AERO_PER_JURID.ID_AERODROMO = 0;
                        obj_TGEND_AERO_PER_JURID.XID_AERO_PER_JURID = CShrapEncryption.EncryptString(dr["ID_AERO_PER_JURID"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_AERO_PER_JURID.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_AERO_PER_JURID.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_AERO_PER_JURID.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        obj_TGEND_AERO_PER_JURID.FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]);
                        obj_TGEND_AERO_PER_JURID.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGEND_AERO_PER_JURID;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_aero_per_jur(T_GEND_AERO_PER_JURID o_TGEND_AERO_PER_JURID)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_aero_per_jur", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGEND_AERO_PER_JURID.ID_AERODROMO);
                    //cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_AERO_PER_JURID.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_AERO_PER_JURID.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERO_PER_JURID.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Propietario", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERO_PER_JURID.FLG_PROPIETARIO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FEC_REG;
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

        public Dictionary<string, object> prd_actualiza_aero_per_jur(T_GEND_AERO_PER_JURID o_TGEND_AERO_PER_JURID)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_aero_per_jur", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aero_Per_Jurid", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_AERO_PER_JURID.XID_AERO_PER_JURID, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGEND_AERO_PER_JURID.ID_AERODROMO);
                    //cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_AERO_PER_JURID.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_AERO_PER_JURID.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERO_PER_JURID.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Propietario", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERO_PER_JURID.FLG_PROPIETARIO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FEC_ACT;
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
        
        public List<T_GEND_AERO_PER_JURID> prd_empresas_x_aerodromo(string PersonaJuridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_empresas_x_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(PersonaJuridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Aero_Per_Jurid", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_AERO_PER_JURID> l_GEND_AERO_PER_JURID = new List<T_GEND_AERO_PER_JURID>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_AERO_PER_JURID obj_TGEND_AERO_PER_JURID = new T_GEND_AERO_PER_JURID();
                        obj_TGEND_AERO_PER_JURID.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"].ToString().Trim());
                        obj_TGEND_AERO_PER_JURID.XID_AERO_PER_JURID = CShrapEncryption.EncryptString(dr["ID_AERO_PER_JURID"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        obj_TGEND_AERO_PER_JURID.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_AERO_PER_JURID.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        obj_TGEND_AERO_PER_JURID.XFECHA_FIN = DataUtil.DateToStrDMY(dr["FECHA_FIN"]);
                        obj_TGEND_AERO_PER_JURID.OACI = dr["OACI"].ToString().Trim();
                        obj_TGEND_AERO_PER_JURID.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGEND_AERO_PER_JURID.FLG_PROPIETARIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PROPIETARIO"].ToString().Trim()));
                        l_GEND_AERO_PER_JURID.Add(obj_TGEND_AERO_PER_JURID);
                    }

                    cn.Close();
                    return l_GEND_AERO_PER_JURID;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_aeroperjurid_xml(XElement xEleAeroPerJurid)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_aeroperjurid_xml", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_XML", OracleDbType.Varchar2, ParameterDirection.Input).Value = xEleAeroPerJurid.ToString();
                    cmd.Parameters.Add("In_EleAeroPerJurid", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAeroPerJurid.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}

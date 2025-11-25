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
    public class T_GEND_EXPLOTADOR_SERVICIO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_EXPLOTADOR_SERVICIO> prd_emp_exp_x_aerodromo(string Id_PersonaJuridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_emp_exp_x_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_PersonaJuridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Aero_Per_Jurid", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GEND_EXPLOTADOR_SERVICIO> l_T_Gend_Explotador_Servicio = new List<T_GEND_EXPLOTADOR_SERVICIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EXPLOTADOR_SERVICIO o_T_Gend_Explotador_Servicio = new T_GEND_EXPLOTADOR_SERVICIO();

                        o_T_Gend_Explotador_Servicio.ID_EXPLOTADOR_SERVICIO = Convert.ToInt32(dr["ID_EXPLOTADOR_SERVICIO"]);
                        o_T_Gend_Explotador_Servicio.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Gend_Explotador_Servicio.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_T_Gend_Explotador_Servicio.OACI = dr["OACI"].ToString();
                        o_T_Gend_Explotador_Servicio.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_Gend_Explotador_Servicio.FLG_PROPIETARIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PROPIETARIO"]));
                        o_T_Gend_Explotador_Servicio.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_T_Gend_Explotador_Servicio.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_T_Gend_Explotador_Servicio.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        o_T_Gend_Explotador_Servicio.XFECHA_FIN = DataUtil.DateToStrDMY(dr["FECHA_FIN"]);
                        o_T_Gend_Explotador_Servicio.XID_EXPLOTADOR_SERVICIO = CShrapEncryption.EncryptString(dr["ID_EXPLOTADOR_SERVICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Gend_Explotador_Servicio.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Gend_Explotador_Servicio.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_T_Gend_Explotador_Servicio.Add(o_T_Gend_Explotador_Servicio);
                    }

                    cn.Close();
                    return l_T_Gend_Explotador_Servicio;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_aero_explot_xml(XElement xEleAeroPerJurid)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_aero_explot_xml", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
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

        public Dictionary<string, object> prd_inserta_aero_explot_servi(T_GEND_EXPLOTADOR_SERVICIO o_TGEND_AERO_PER_JURID)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_aero_explot_servi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGEND_AERO_PER_JURID.ID_AERODROMO);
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

        public Dictionary<string, object> prd_act_aero_explot_servi(T_GEND_EXPLOTADOR_SERVICIO o_TGEND_AERO_PER_JURID)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_act_aero_explot_servi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Explotador_Servicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_AERO_PER_JURID.XID_EXPLOTADOR_SERVICIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERO_PER_JURID.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGEND_AERO_PER_JURID.ID_AERODROMO);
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
    }
}

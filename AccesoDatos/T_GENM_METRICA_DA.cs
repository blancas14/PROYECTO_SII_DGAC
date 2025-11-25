using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_METRICA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_metrica(T_GENM_METRICA o_Metrica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_inserta_metrica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Metrica.ID_USUARIO);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Metrica.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Metrica.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Flg_Usuario_Interno", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Metrica.FLG_USUARIO_INTERNO).ToString();
                    cmd.Parameters.Add("In_Fecha_Ingreso", OracleDbType.Date, ParameterDirection.Input).Value = o_Metrica.FECHA_INGRESO.Date;  //DataUtil.ObjectToDateTime(o_Metrica.FECHA_INGRESO).ToString("dd'/'MM'/'yyyy");
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Metrica.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Metrica.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_METRICA> prd_rpt_metrica(string fec_inicio, string fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_rpt_metrica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fec_inicio.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cur_Metrica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_METRICA> l_Genm_Metrica = new List<T_GENM_METRICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_METRICA o_Metrica = new T_GENM_METRICA();
                        o_Metrica.XFECHA_INGRESO = DataUtil.ObjectToStringTryParse(dr["FECHA_INGRESO"]);
                        o_Metrica.VALOR = DataUtil.ObjectToIntTryParse(dr["VALOR"]);
                        //o_Metrica.FECHA_INGRESO = DataUtil.ObjectToDateTime(dr["FECHA_INGRESO"]);
                        //o_Metrica.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        //o_Metrica.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        //o_Metrica.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        //o_Metrica.DIA_MES = DataUtil.ObjectToStringTryParse(dr["DIA_MES"]);
                        l_Genm_Metrica.Add(o_Metrica);
                    }

                    cn.Close();
                    return l_Genm_Metrica;
                }
            }
        }

        public List<T_GENM_METRICA> prd_rpt_metrica_filtro(string fec_inicio, string fec_fin, bool In_Flg, string Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_rpt_metrica_filtro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fec_inicio.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Flg_Usuario", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(In_Flg).ToString();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Usuario;
                    cmd.Parameters.Add("Out_Cur_Metrica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_METRICA> l_Genm_Metrica = new List<T_GENM_METRICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_METRICA o_Metrica = new T_GENM_METRICA();
                        o_Metrica.XFECHA_INGRESO = DataUtil.ObjectToStringTryParse(dr["FECHA_INGRESO"]);
                        o_Metrica.VALOR = DataUtil.ObjectToIntTryParse(dr["VALOR"]);
                        //o_Metrica.FECHA_INGRESO = DataUtil.ObjectToDateTime(dr["FECHA_INGRESO"]);
                        //o_Metrica.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        //o_Metrica.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        //o_Metrica.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        //o_Metrica.DIA_MES = DataUtil.ObjectToStringTryParse(dr["DIA_MES"]);
                        l_Genm_Metrica.Add(o_Metrica);
                    }

                    cn.Close();
                    return l_Genm_Metrica;
                }
            }
        }

    }
}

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
    public class T_GENM_CAMBIO_HELICE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los cambios de hélice*/
        public List<T_GENM_CAMBIO_HELICE_PA> prd_sel_pag_cambio_helice(string txtRegistroNew, string XITEM, string txtHelSerieAnt, string txtHelSerieAct, string txtFechaDesde, string txtFechaHasta, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_cambio_helice", cn))
                {

                    string FECHADESDE = txtFechaDesde.Equals(string.Empty) == true ? "0" : txtFechaDesde.ToString().Trim();
                    string FECHAHASTA = txtFechaHasta.Equals(string.Empty) == true ? "0" : txtFechaHasta.ToString().Trim();
                    string SERIEANT = txtHelSerieAnt.Equals(string.Empty) == true ? "0" : txtHelSerieAnt.ToString().Trim().ToUpper();
                    string SERIEACT = txtHelSerieAct.Equals(string.Empty) == true ? "0" : txtHelSerieAct.ToString().Trim().ToUpper();
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(txtRegistroNew.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Item", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XITEM.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Serie_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = SERIEANT;
                    cmd.Parameters.Add("In_Serie_Nueva", OracleDbType.Varchar2, ParameterDirection.Input).Value = SERIEACT;
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = FECHADESDE;
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = FECHAHASTA;
                    cmd.Parameters.Add("Out_Cur_Cambio_Helice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAMBIO_HELICE_PA> l_GENM_CAMBIOHELICEPA = new List<T_GENM_CAMBIO_HELICE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAMBIO_HELICE_PA o_TGENM_CAMBIOHELICEPA = new T_GENM_CAMBIO_HELICE_PA();


                        o_TGENM_CAMBIOHELICEPA.XCAMBIOHELICEPA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_HELICE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOHELICEPA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOHELICEPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOHELICEPA.XHELICESPA = CShrapEncryption.EncryptString(dr["ID_HELICES_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOHELICEPA.NUMERO_SERIE_ANTERIOR = dr["NUMERO_SERIE_ANTERIOR"].ToString().Trim();
                        o_TGENM_CAMBIOHELICEPA.NUMERO_SERIE_NUEVO = dr["NUMERO_SERIE_NUEVO"].ToString().Trim();
                        o_TGENM_CAMBIOHELICEPA.DOCUMENTO_CAMBIO = dr["DOCUMENTO_CAMBIO"].ToString().Trim();
                        o_TGENM_CAMBIOHELICEPA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_TGENM_CAMBIOHELICEPA.XFECHA_DOCUMENTO = dr["FECHA_DOCUMENTO"].ToString().Trim();
                        o_TGENM_CAMBIOHELICEPA.XFECHA_CAMBIO_HELICE = DataUtil.DateToStrDMY(dr["FECHA_CAMBIO_HELICE"]);
                        o_TGENM_CAMBIOHELICEPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_CAMBIOHELICEPA.Add(o_TGENM_CAMBIOHELICEPA);
                    }

                    cn.Close();
                    return l_GENM_CAMBIOHELICEPA;
                }
            }
        }

        /*Permite insertar los cambios de hélice*/
        public Dictionary<string, object> prd_inserta_cambio_helice(T_GENM_CAMBIO_HELICE_PA o_TGENM_CAMBIOHELICEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_cambio_helice", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOHELICEPA.XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helices_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOHELICEPA.XHELICESPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOHELICEPA.XCONTREGISTRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Serie_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOHELICEPA.NUMERO_SERIE_ANTERIOR.ToUpper();
                    cmd.Parameters.Add("In_Numero_Serie_Nuevo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOHELICEPA.NUMERO_SERIE_NUEVO.ToUpper();
                    cmd.Parameters.Add("In_Documento_Cambio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_CAMBIOHELICEPA.DOCUMENTO_CAMBIO);
                    cmd.Parameters.Add("In_Fecha_Documento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOHELICEPA.FECHA_DOCUMENTO;
                    cmd.Parameters.Add("In_Fecha_Cambio_Helice", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_CAMBIOHELICEPA.XFECHA_CAMBIO_HELICE);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_CAMBIOHELICEPA.OBSERVACION);

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CAMBIOHELICEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOHELICEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOHELICEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOHELICEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOHELICEPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Aeronave_PA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Persona_Juridica", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Helice_PA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Contregistro", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Item", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOHELICEPA.XITEM, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", cmd.Parameters[16].Value.ToString().Trim());
                    result.Add("Id_Persona_Juridica", cmd.Parameters[17].Value.ToString().Trim());
                    result.Add("Id_Helices_PA", cmd.Parameters[18].Value.ToString().Trim());
                    result.Add("Id_Contregistro", cmd.Parameters[19].Value.ToString().Trim());

                    return result;

                }
            }
        }
        /*Permite listar los cambios de hélice por el identificador propio del cambio del hélice*/
        public T_GENM_CAMBIO_HELICE_PA prd_detalle_cambio_helice(T_GENM_CAMBIO_HELICE_PA o_TGENM_CAMBIOHELICEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_cambio_helice", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cambio_Helice_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CAMBIOHELICEPA.XCAMBIOHELICEPA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Cambio_Helice_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CAMBIO_HELICE_PA obj_TGENM_CAMBIOHELICEPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_CAMBIOHELICEPA = new T_GENM_CAMBIO_HELICE_PA();
                        obj_TGENM_CAMBIOHELICEPA.ID_CAMBIO_HELICE_PA = 0;
                        obj_TGENM_CAMBIOHELICEPA.XCAMBIOHELICEPA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_HELICE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOHELICEPA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOHELICEPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOHELICEPA.XHELICESPA = CShrapEncryption.EncryptString(dr["ID_HELICES_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOHELICEPA.NUMERO_SERIE_ANTERIOR = dr["NUMERO_SERIE_ANTERIOR"].ToString().Trim();
                        obj_TGENM_CAMBIOHELICEPA.NUMERO_SERIE_NUEVO = dr["NUMERO_SERIE_NUEVO"].ToString().Trim();
                        obj_TGENM_CAMBIOHELICEPA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_TGENM_CAMBIOHELICEPA.DOCUMENTO_CAMBIO = dr["DOCUMENTO_CAMBIO"].ToString().Trim();
                        obj_TGENM_CAMBIOHELICEPA.FECHA_DOCUMENTO = DataUtil.ObjectToDateTime(dr["FECHA_DOCUMENTO"]);
                        obj_TGENM_CAMBIOHELICEPA.FECHA_CAMBIO_HELICE = DataUtil.StrToDateDMY(dr["FECHA_CAMBIO_HELICE"]); 
                    }

                    cn.Close();
                    return obj_TGENM_CAMBIOHELICEPA;

                }
            }
        }

    }
}

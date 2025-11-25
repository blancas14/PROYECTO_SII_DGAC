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
    public class T_GENM_CAMBIO_MATRICULA_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar los cambios de la matrícula*/
        public Dictionary<string, object> prd_inserta_cambio_matricula(T_GENM_CAMBIO_MATRICULA_PA o_TGENM_CAMBIOMATRICULAPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_cambio_matricula", cn))
                {
                    string DICTAMEN = o_TGENM_CAMBIOMATRICULAPA.DICTAMEN == null ? "" : o_TGENM_CAMBIOMATRICULAPA.DICTAMEN.ToUpper().ToString().Trim();
                    string TOMO = o_TGENM_CAMBIOMATRICULAPA.TOMO == null ? "" : o_TGENM_CAMBIOMATRICULAPA.TOMO.ToUpper().ToString().Trim();
                    string ASIENTO = o_TGENM_CAMBIOMATRICULAPA.ASIENTO == null ? "" : o_TGENM_CAMBIOMATRICULAPA.ASIENTO.ToUpper().ToString().Trim();
                    
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOMATRICULAPA.XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOMATRICULAPA.XCONTREGISTRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Matricula_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.MATRICULA_ANTERIOR.ToUpper();
                    cmd.Parameters.Add("In_Dictamen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DICTAMEN==null ?"":DICTAMEN;
                    cmd.Parameters.Add("In_Matricula_Nueva", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.MATRICULA_NUEVA.ToUpper();
                    cmd.Parameters.Add("In_Nrotitulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.NRO_TITULO==null?"":o_TGENM_CAMBIOMATRICULAPA.NRO_TITULO.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.FECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Tomo", OracleDbType.Varchar2, ParameterDirection.Input).Value = TOMO==null?"":TOMO;
                    cmd.Parameters.Add("In_Fecha_Vigencia", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.XFECHA_VIGENCIA==null?DataUtil.StrToDateDMY("01/01/1900"):DataUtil.StrToDateDMY(o_TGENM_CAMBIOMATRICULAPA.XFECHA_VIGENCIA);
                    cmd.Parameters.Add("In_Asiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = ASIENTO==null?"":ASIENTO;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.OBSERVACION==null?"":o_TGENM_CAMBIOMATRICULAPA.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Cambio_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_CAMBIOMATRICULAPA.ID_TIPO_CAMBIO_PA);
                    cmd.Parameters.Add("In_Id_Tipo_Cambio_Matricula_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOMATRICULAPA.XTIPOCAMBIOMATRICULAPA, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CAMBIOMATRICULAPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOMATRICULAPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Aeronave_PA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Persona_Juridica", OracleDbType.Int32).Direction = ParameterDirection.Output;

                   
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", cmd.Parameters[20].Value.ToString().Trim());
                    result.Add("Id_Persona_Juridica", cmd.Parameters[21].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite listar los cambios de la matrícula por el identificador propio del cambio de matricula*/
        public T_GENM_CAMBIO_MATRICULA_PA prd_detalle_cambio_matricula(T_GENM_CAMBIO_MATRICULA_PA o_TGENM_CAMBIOMATRICULAPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_cambio_matricula", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cambio_Matricula_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CAMBIOMATRICULAPA.XCAMBIO_MATRICULA_PA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Cambio_Matricula_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CAMBIO_MATRICULA_PA obj_TGENM_CAMBIOMATRICULAPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_CAMBIOMATRICULAPA = new T_GENM_CAMBIO_MATRICULA_PA();
                        obj_TGENM_CAMBIOMATRICULAPA.ID_CAMBIO_MATRICULA_PA = 0;
                        obj_TGENM_CAMBIOMATRICULAPA.XCAMBIO_MATRICULA_PA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_MATRICULA_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOMATRICULAPA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOMATRICULAPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        //obj_TGENM_CAMBIOMATRICULAPA.XTIPOCAMBIOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOMATRICULAPA.ID_TIPO_CAMBIO_PA = Convert.ToInt32(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim());
                        obj_TGENM_CAMBIOMATRICULAPA.XTIPOCAMBIOMATRICULAPA = CShrapEncryption.EncryptString(dr["ID_TIPO_CAMBIO_MATRICULA_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOMATRICULAPA.MATRICULA_ANTERIOR = dr["MATRICULA_ANTERIOR"].ToString().Trim();
                        obj_TGENM_CAMBIOMATRICULAPA.MATRICULA_NUEVA = dr["MATRICULA_NUEVA"].ToString().Trim();
                        obj_TGENM_CAMBIOMATRICULAPA.DICTAMEN = dr["DICTAMEN"].ToString().Trim();
                        obj_TGENM_CAMBIOMATRICULAPA.NRO_TITULO = dr["NRO_TITULO"].ToString().Trim();
                        obj_TGENM_CAMBIOMATRICULAPA.TOMO = dr["TOMO"].ToString().Trim();
                        obj_TGENM_CAMBIOMATRICULAPA.ASIENTO = dr["ASIENTO"].ToString().Trim();
                        obj_TGENM_CAMBIOMATRICULAPA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_TGENM_CAMBIOMATRICULAPA.FECHA_VIGENCIA = DataUtil.ObjectToDateTime(dr["FECHA_VIGENCIA"]);
                        obj_TGENM_CAMBIOMATRICULAPA.FECHA_EXPEDICION = DataUtil.ObjectToDateTime(dr["FECHA_EXPEDICION"]); ;
                    }

                    cn.Close();
                    return obj_TGENM_CAMBIOMATRICULAPA;

                }
            }
        }

        /*Permite paginar los cambios de la matrícula*/
        public List<T_GENM_CAMBIO_MATRICULA_PA> prd_sel_pag_cambio_matricula(string txtContRegistro, string txtMatriculaAnt, string txtMatriculaAct, string txtProMotivo, string txtProMotivoMatricula, string txtFechaDesde, string txtFechaHasta, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_cambio_matricula", cn))
                {
                    //string TIPOCAMBIO = txtProMotivo.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtProMotivo.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOCAMBIO = txtProMotivo.Equals(string.Empty) == true ? "0" : txtProMotivo.ToString().Trim();
                    string TIPOCAMBIOMATRI = txtProMotivoMatricula.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtProMotivoMatricula.ToString().Trim(), VariablesWeb.AuthKey);
                    string FECHADESDE = txtFechaDesde.Equals(string.Empty) == true ? "0" : txtFechaDesde.ToString().Trim();
                    string FECHAHASTA = txtFechaHasta.Equals(string.Empty) == true ? "0" : txtFechaHasta.ToString().Trim();
                    string MATRICULAANT = txtMatriculaAnt.Equals(string.Empty) == true ? "0" : txtMatriculaAnt.ToString().Trim().ToUpper();
                    string MATRICULAACT = txtMatriculaAct.Equals(string.Empty) == true ? "0" : txtMatriculaAct.ToString().Trim().ToUpper();

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(txtContRegistro.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Matricula_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULAANT;
                    cmd.Parameters.Add("In_Matricula_Nuevo", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULAACT;
                    cmd.Parameters.Add("In_Tipo_Cambio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOCAMBIO);
                    cmd.Parameters.Add("In_Tipo_Cambio_Matricula", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOCAMBIOMATRI);
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = FECHADESDE;
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = FECHAHASTA;
                    cmd.Parameters.Add("Out_Cur_Cambio_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAMBIO_MATRICULA_PA> l_GENM_CAMBIOMATRICULAPA = new List<T_GENM_CAMBIO_MATRICULA_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAMBIO_MATRICULA_PA o_TGENM_CAMBIOMATRICULAPA = new T_GENM_CAMBIO_MATRICULA_PA();
                        o_TGENM_CAMBIOMATRICULAPA.XCAMBIO_MATRICULA_PA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_MATRICULA_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOMATRICULAPA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOMATRICULAPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_TGENM_CAMBIOMATRICULAPA.XTIPOCAMBIOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOMATRICULAPA.ID_TIPO_CAMBIO_PA = Convert.ToInt32(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim());
                        o_TGENM_CAMBIOMATRICULAPA.MATRICULA_ANTERIOR = dr["MATRICULA_ANTERIOR"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.MATRICULA_NUEVA = dr["MATRICULA_NUEVA"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.XDESCTIPOCAMBIO = dr["DESTIPOCAMBIO"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.XDESCTIPOCAMBIOMATRI = dr["DESTIPOCAMBIOMATRICULA"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.NRO_TITULO = dr["NRO_TITULO"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.DICTAMEN = dr["DICTAMEN"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.TOMO = dr["TOMO"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.XFECHA_VIGENCIA = DataUtil.DateToStrDMY(dr["FECHA_VIGENCIA"]);
                        o_TGENM_CAMBIOMATRICULAPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[10].Value.ToString().Trim());
                        l_GENM_CAMBIOMATRICULAPA.Add(o_TGENM_CAMBIOMATRICULAPA);
                    }



                    cn.Close();
                    return l_GENM_CAMBIOMATRICULAPA;
                }
            }
        }


    }
}

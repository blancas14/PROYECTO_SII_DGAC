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
    public class T_GENM_RPT_IDE_DA : BaseConexion
    {
        public BEReporteIDE prd_rpt_filtro()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_IDE.prd_rpt_filtro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Chequeo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Instructor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteIDE o_Genm_Reporte = new BEReporteIDE();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }

                    List<T_MAE_MES> l_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mes.Add(o_Mes);
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    List<T_MAE_TIPO_CHEQUEO> l_Tipo_Chequeo = new List<T_MAE_TIPO_CHEQUEO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_CHEQUEO o_Tipo_Chequeo = new T_MAE_TIPO_CHEQUEO();
                        o_Tipo_Chequeo.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Tipo_Chequeo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Chequeo.Add(o_Tipo_Chequeo);
                    }

                    List<T_MAE_TIPO_EVALUACION> l_Tipo_Evaluacion = new List<T_MAE_TIPO_EVALUACION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_EVALUACION o_Tipo_Evaluacion = new T_MAE_TIPO_EVALUACION();
                        o_Tipo_Evaluacion.ID_TIPO_EVALUACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_EVALUACION"]);
                        o_Tipo_Evaluacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Evaluacion.Add(o_Tipo_Evaluacion);
                    }

                    List<string> l_Modelo_Aeronave = new List<string>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_Modelo_Aeronave.Add(DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]));
                    }

                    List<T_MAE_ESTADO_EVALUACION_IDE> l_Estado_Evaluacion = new List<T_MAE_ESTADO_EVALUACION_IDE>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_ESTADO_EVALUACION_IDE o_Estado_Evaluacion = new T_MAE_ESTADO_EVALUACION_IDE();
                        o_Estado_Evaluacion.ID_ESTADO_EVALUACION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_EVALUACION_IDE"]);
                        o_Estado_Evaluacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Estado_Evaluacion.Add(o_Estado_Evaluacion);
                    }                                       

                    List<T_GENM_PERSONA_NATURAL> l_Inspector = new List<T_GENM_PERSONA_NATURAL>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Inspector = new T_GENM_PERSONA_NATURAL();
                        o_Inspector.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Inspector.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        l_Inspector.Add(o_Inspector);
                    }

                    List<T_GENM_PERSONA_NATURAL> l_Instructor = new List<T_GENM_PERSONA_NATURAL>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Instructor = new T_GENM_PERSONA_NATURAL();
                        o_Instructor.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Instructor.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSTRUCTOR"]);
                        l_Instructor.Add(o_Instructor);
                    }

                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;
                    o_Genm_Reporte.l_T_Mae_Mes = l_Mes;
                    o_Genm_Reporte.l_T_Genm_Persona_Juridica = l_Persona_Juridica;
                    o_Genm_Reporte.l_T_Mae_Tipo_Chequeo = l_Tipo_Chequeo;
                    o_Genm_Reporte.l_T_Mae_Tipo_Evaluacion = l_Tipo_Evaluacion;
                    o_Genm_Reporte.l_T_Modelo_Aeronave = l_Modelo_Aeronave;
                    o_Genm_Reporte.l_T_Mae_Estado_Evaluacion = l_Estado_Evaluacion;
                    o_Genm_Reporte.l_T_Genm_Inspector = l_Inspector;
                    o_Genm_Reporte.l_T_Genm_Instructor = l_Instructor;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEReporteIDE prd_rpt_filtro_ext(int Id_Instructor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_IDE.prd_rpt_filtro_ext", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Instructor", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Instructor;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Chequeo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Instructor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteIDE o_Genm_Reporte = new BEReporteIDE();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }

                    List<T_MAE_MES> l_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mes.Add(o_Mes);
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    List<T_MAE_TIPO_CHEQUEO> l_Tipo_Chequeo = new List<T_MAE_TIPO_CHEQUEO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_CHEQUEO o_Tipo_Chequeo = new T_MAE_TIPO_CHEQUEO();
                        o_Tipo_Chequeo.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Tipo_Chequeo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Chequeo.Add(o_Tipo_Chequeo);
                    }

                    List<T_MAE_TIPO_EVALUACION> l_Tipo_Evaluacion = new List<T_MAE_TIPO_EVALUACION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_EVALUACION o_Tipo_Evaluacion = new T_MAE_TIPO_EVALUACION();
                        o_Tipo_Evaluacion.ID_TIPO_EVALUACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_EVALUACION"]);
                        o_Tipo_Evaluacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Evaluacion.Add(o_Tipo_Evaluacion);
                    }

                    List<string> l_Modelo_Aeronave = new List<string>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_Modelo_Aeronave.Add(DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]));
                    }

                    List<T_MAE_ESTADO_EVALUACION_IDE> l_Estado_Evaluacion = new List<T_MAE_ESTADO_EVALUACION_IDE>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_ESTADO_EVALUACION_IDE o_Estado_Evaluacion = new T_MAE_ESTADO_EVALUACION_IDE();
                        o_Estado_Evaluacion.ID_ESTADO_EVALUACION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_EVALUACION_IDE"]);
                        o_Estado_Evaluacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Estado_Evaluacion.Add(o_Estado_Evaluacion);
                    }

                    List<T_GENM_PERSONA_NATURAL> l_Inspector = new List<T_GENM_PERSONA_NATURAL>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Inspector = new T_GENM_PERSONA_NATURAL();
                        o_Inspector.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Inspector.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        l_Inspector.Add(o_Inspector);
                    }

                    List<T_GENM_PERSONA_NATURAL> l_Instructor = new List<T_GENM_PERSONA_NATURAL>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Instructor = new T_GENM_PERSONA_NATURAL();
                        o_Instructor.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Instructor.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSTRUCTOR"]);
                        l_Instructor.Add(o_Instructor);
                    }

                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;
                    o_Genm_Reporte.l_T_Mae_Mes = l_Mes;
                    o_Genm_Reporte.l_T_Genm_Persona_Juridica = l_Persona_Juridica;
                    o_Genm_Reporte.l_T_Mae_Tipo_Chequeo = l_Tipo_Chequeo;
                    o_Genm_Reporte.l_T_Mae_Tipo_Evaluacion = l_Tipo_Evaluacion;
                    o_Genm_Reporte.l_T_Modelo_Aeronave = l_Modelo_Aeronave;
                    o_Genm_Reporte.l_T_Mae_Estado_Evaluacion = l_Estado_Evaluacion;
                    o_Genm_Reporte.l_T_Genm_Inspector = l_Inspector;
                    o_Genm_Reporte.l_T_Genm_Instructor = l_Instructor;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEReporteIDE prd_rpt_dashboard_one(string Id_Ano, string Id_Mes, string Id_Persona_Juridica, string Id_Persona_Natural, string Id_Tipo_Chequeo, string Id_Tipo_Evaluacion, string Id_Estado, string Id_Modelo_Aeronave,  string Id_Instructor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_IDE.prd_rpt_dashboard_one", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano.Equals(string.Empty) ? "0" : Id_Ano;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.Equals(string.Empty) ? "0" : Id_Mes;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.Equals(string.Empty) ? "0" : Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Natural.Equals(string.Empty) ? "0" : Id_Persona_Natural;
                    cmd.Parameters.Add("In_Id_Tipo_Chequeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Chequeo.Equals(string.Empty) ? "0" : Id_Tipo_Chequeo;
                    cmd.Parameters.Add("In_Id_Tipo_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Evaluacion.Equals(string.Empty) ? "0" : Id_Tipo_Evaluacion;
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Estado.Equals(string.Empty) ? "0" : Id_Estado;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Modelo_Aeronave.Equals(string.Empty) ? "0" : Id_Modelo_Aeronave;
                    cmd.Parameters.Add("In_Id_Instructor", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Instructor.Equals(string.Empty) ? "0" : Id_Instructor;
                    cmd.Parameters.Add("Out_Cur_Por_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Por_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_IDE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Por_Modelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Chequeo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteIDE o_Genm_Reporte = new BEReporteIDE();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<string> l_Anio_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Anio_1.Add(DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]));
                    }

                    List<string> l_Color_Anio_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Color_Anio_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["COLOR"]) + '"');
                    }

                    List<string> l_Total_Anio_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Total_Anio_1.Add(DataUtil.ObjectToStringTryParse(dr["TOTAL_ANO"]));
                    }

                    List<string> l_Mes_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Mes_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["DESC_MES"]) + '"');
                    }

                    List<string> l_Total_Mes_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Total_Mes_1.Add(DataUtil.ObjectToStringTryParse(dr["TOTAL_MES"]));
                    }

                    List<BEReporteIDE> l_IDE = new List<BEReporteIDE>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        BEReporteIDE o_IDE = new BEReporteIDE();
                        o_IDE.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_IDE.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_IDE.ID_TIPO_EVALUACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_EVALUACION"]);
                        o_IDE.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_IDE.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_IDE.DESC_ANO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_IDE.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        l_IDE.Add(o_IDE);
                    }

                    List<string> l_Modelo_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Modelo_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]) + '"');
                    }

                    List<string> l_Total_MODELO_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Total_MODELO_1.Add(DataUtil.ObjectToStringTryParse(dr["TOTAL_MODELO"]));
                    }

                    List<T_MAE_TIPO_CHEQUEO> l_Tipo_Chequeo = new List<T_MAE_TIPO_CHEQUEO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_CHEQUEO o_Tipo_Chequeo = new T_MAE_TIPO_CHEQUEO();
                        o_Tipo_Chequeo.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Tipo_Chequeo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Chequeo.TotalVirtual = DataUtil.ObjectToIntTryParse(dr["TOTAL_CHEQUEO"]);
                        l_Tipo_Chequeo.Add(o_Tipo_Chequeo);
                    }

                    List<string> l_Chequeo_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Chequeo_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + '"');
                    }

                    o_Genm_Reporte.DESC_ANO = String.Join(",", l_Anio_1.ToArray());
                    o_Genm_Reporte.DESC_COLOR_ANO = String.Join(",", l_Color_Anio_1.ToArray());
                    o_Genm_Reporte.TOTAL_ANO = String.Join(",", l_Total_Anio_1.ToArray());
                    o_Genm_Reporte.DESC_MES = String.Join(",", l_Mes_1.ToArray());
                    o_Genm_Reporte.TOTAL_MES = String.Join(",", l_Total_Mes_1.ToArray());

                    o_Genm_Reporte.l_T_Genm_Ide = l_IDE;
                    o_Genm_Reporte.l_T_Desc_Anio = l_Anio_1;
                    o_Genm_Reporte.l_T_Mae_Tipo_Chequeo = l_Tipo_Chequeo;
                    o_Genm_Reporte.DESC_TIPO_CHEQUEO = String.Join(",", l_Chequeo_1.ToArray());

                    o_Genm_Reporte.DESC_MODELO = String.Join(",", l_Modelo_1.ToArray());
                    o_Genm_Reporte.TOTAL_MODELO = String.Join(",", l_Total_MODELO_1.ToArray());

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }
    }
}

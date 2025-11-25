$(document).ready(function () {

    $(window).load(function () {

        $("#l_T_Genm_Persona_Juridica_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                if ($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_Tipo_Aeronave_pa").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                if ($("#T_Mae_Tipo_Aeronave_pa").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_Tipo_Aeronave_pa2").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                if ($("#T_Mae_Tipo_Aeronave_pa2").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_Tipo_Aeronave_pa3").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                if ($("#T_Mae_Tipo_Aeronave_pa3").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_Tipo_Aeronave_pa4").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                if ($("#T_Mae_Tipo_Aeronave_pa4").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_Tipo_Aeronave_pa9").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                if ($("#T_Mae_Tipo_Aeronave_pa9").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_Tipo_Aeronave_pa10").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                if ($("#T_Mae_Tipo_Aeronave_pa10").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_Ano").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


        $("#l_T_Genm_Persona_Juridica_IdRpt2").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report2").html('');

                if ($("#l_T_Genm_Persona_Juridica_IdRpt2").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_AnoRPt2").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report2").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Genm_Persona_Juridica_IdRpt7").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report7").html('');

                if ($("#l_T_Genm_Persona_Juridica_IdRpt7").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_AnoRPt7").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report7").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Genm_Persona_Juridica_IdRpt8").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report8").html('');

                if ($("#l_T_Genm_Persona_Juridica_IdRpt8").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_AnoRPt8").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report8").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Genm_Persona_Juridica_IdRpt9").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report9").html('');

                if ($("#l_T_Genm_Persona_Juridica_IdRpt9").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_AnoRPt9").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report9").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Genm_Persona_Juridica_IdRpt10").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report10").html('');

                if ($("#l_T_Genm_Persona_Juridica_IdRpt10").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                    this.value([0]);
                }
            }
        });

        $("#T_Mae_AnoRPt10").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report10").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });
    });

    $("#MATRICULA").keyup(function () {
        $("#div_Report1").html('');
    });


    //INICIO REPORTE 3

    $("#l_T_Genm_Persona_Juridica_Id_RPT3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report3").html('');

            if ($("#l_T_Genm_Persona_Juridica_Id_RPT3").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);
            }
        }
    });

    $("#T_Mae_Ano_RPT3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report3").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#T_Mae_Mes_RPT3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report3").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    //FIN REPORTE 3

    //INICIO REPORTE 5

    $("#l_T_Genm_Persona_Juridica_Id_RPT5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report3").html('');

            if ($("#l_T_Genm_Persona_Juridica_Id_RPT5").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);
            }
        }
    });

    $("#T_Mae_Ano_RPT5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report3").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#T_Mae_Mes_RPT5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report3").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#T_Mae_Tipo_Aeronave_pa5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report1").html('');

            if ($("#T_Mae_Tipo_Aeronave_pa5").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);
            }
        }
    });

    //FIN REPORTE 5

    //INICIO REPORTE 4

    $("#l_T_Genm_Persona_Juridica_Id_RPT4").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report4").html('');

            if ($("#l_T_Genm_Persona_Juridica_Id_RPT4").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);
            }
        }
    });

    $("#T_Mae_Ano_RPT4").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report4").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#T_Mae_Mes_RPT4").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report4").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    //FIN REPORTE 4

    $("#btnMostrar").click(function () {
        
        fn_MostrarReporteHorasXAeronave();
    });

    $("#btnLimpiar").click(function () {
        LimpiarDatosRPT1();
        $("#div_Report1").html('');
    });

    $("#btnExportar").click(function () {
        fn_ExportarReporteHorasXAeronave();
    });


    $("#btnMostrarRPT2").click(function () {

        fn_MostrarResumenHorasdeVuelo();
    });

    $("#btnLimpiarRPT2").click(function () {
        LimpiarDatosRPT2();
        $("#div_Report2").html('');
    });

    $("#btnExportarRPT2").click(function () {
        fn_ExportarResumenHorasdeVuelo();
    });




    $("#btnMostrarRPT3").click(function () {
        fn_MostrarParteMensualMotores();
    });

    $("#btnLimpiarRPT3").click(function () {
        LimpiarDatosRPT3();
        $("#div_Report3").html('');
    });

    $("#btnExportarRPT3").click(function () {
        fn_ExportarParteMensualMotores();
    });



    $("#btnMostrarRPT4").click(function () {
        fn_MostrarParteMensualAeronave();
    });

    $("#btnLimpiarRPT4").click(function () {
        LimpiarDatosRPT4();
        $("#div_Report4").html('');
    });

    $("#btnExportarRPT4").click(function () {
        fn_ExportarParteMensualAeronave();
    });


    $("#btnMostrarRPT9").click(function () {

        fn_MostrarReporteHorasXMotores();
    });

    $("#btnLimpiarRPT9").click(function () {
        LimpiarDatosRPT9();
        $("#div_Report9").html('');
    });

    $("#btnExportarRPT9").click(function () {
        fn_ExportarReporteHorasXMotores();
    });


    $("#btnMostrarRPT10").click(function () {

        fn_MostrarReporteHorasXHelices();
    });

    $("#btnLimpiarRPT10").click(function () {
        LimpiarDatosRPT10();
        $("#div_Report10").html('');
    });

    $("#btnExportarRPT10").click(function () {
        fn_ExportarReporteHorasXHelices();
    });


    /*INICIO*/

    $("#btnMostrarRPT5").click(function () {
        fn_MostrarParteMensualHelices();
    });

    $("#btnLimpiarRPT5").click(function () {
        LimpiarDatosRPT5();
        $("#div_Report5").html('');
    });

    $("#btnExportarRPT5").click(function () {
        fn_ExportarParteMensualHelices();
    });

    /*FIN*/
    $("#btnMostrarRPT7").click(function () {
        fn_MostrarReporteHorasXMotor();
    });

    $("#btnLimpiarRPT7").click(function () {
        LimpiarDatosRPT7();
        $("#div_Report7").html('');
    });

    $("#btnExportarRPT7").click(function () {
        fn_ExportarResumenHorasMotordeVuelo();
    });




    $("#btnMostrarRPT8").click(function () {
        fn_MostrarReporteHorasXHelice();
    });

    $("#btnLimpiarRPT8").click(function () {
        LimpiarDatosRPT8();
        $("#div_Report8").html('');
    });

    $("#btnExportarRPT8").click(function () {
        fn_ExportarResumenHorasHelicedeVuelo();
    });

});


function LimpiarDatosRPT1() {

    $("#div_Report1").html('');
    $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value('');
    $("#T_Mae_Tipo_Aeronave_pa").data("kendoMultiSelect").value('');
    $("#T_Mae_Ano").data("kendoComboBox").value('');
    $("#MATRICULA").val('');
}

function LimpiarDatosRPT2() {

    $("#div_Report2").html('');
    $("#l_T_Genm_Persona_Juridica_IdRpt2").data("kendoMultiSelect").value('');
    $("#T_Mae_Tipo_Aeronave_pa2").data("kendoMultiSelect").value('');
    $("#T_Mae_AnoRPt2").data("kendoComboBox").value('');
}

function LimpiarDatosRPT3(){
    $("#div_Report3").html('');
    $("#l_T_Genm_Persona_Juridica_Id_RPT3").data("kendoMultiSelect").value('');
    $("#T_Mae_Tipo_Aeronave_pa3").data("kendoMultiSelect").value('');
    $("#T_Mae_Ano_RPT3").data("kendoComboBox").value('');
    $("#T_Mae_Mes_RPT3").data("kendoComboBox").value('');
    $("#MATRICULA_RPT3").val('');
}

function LimpiarDatosRPT4() {
    $("#div_Report4").html('');
    $("#l_T_Genm_Persona_Juridica_Id_RPT4").data("kendoMultiSelect").value('');
    $("#T_Mae_Tipo_Aeronave_pa4").data("kendoMultiSelect").value('');
    $("#T_Mae_Ano_RPT4").data("kendoComboBox").value('');
    $("#T_Mae_Mes_RPT4").data("kendoComboBox").value('');
    $("#MATRICULA_RPT4").val('');
}

function LimpiarDatosRPT5() {
    $("#div_Report5").html('');
    $("#l_T_Genm_Persona_Juridica_Id_RPT5").data("kendoMultiSelect").value('');
    $("#T_Mae_Tipo_Aeronave_pa5").data("kendoMultiSelect").value('');
    $("#T_Mae_Ano_RPT5").data("kendoComboBox").value('');
    $("#T_Mae_Mes_RPT5").data("kendoComboBox").value('');
    $("#MATRICULA_RPT5").val('');
}

function LimpiarDatosRPT7() {

    $("#div_Report7").html('');
    $("#l_T_Genm_Persona_Juridica_IdRpt7").data("kendoMultiSelect").value('');
    $("#T_Mae_AnoRPt7").data("kendoComboBox").value('');
}

function LimpiarDatosRPT8() {

    $("#div_Report8").html('');
    $("#l_T_Genm_Persona_Juridica_IdRpt8").data("kendoMultiSelect").value('');
    $("#T_Mae_AnoRPt8").data("kendoComboBox").value('');
}

function LimpiarDatosRPT9() {

    $("#div_Report9").html('');
    $("#l_T_Genm_Persona_Juridica_IdRpt9").data("kendoMultiSelect").value('');
    $("#T_Mae_Tipo_Aeronave_pa9").data("kendoMultiSelect").value('');
    $("#T_Mae_AnoRPt9").data("kendoComboBox").value('');
    $("#MATRICULA").val('');
}

function LimpiarDatosRPT10() {

    $("#div_Report10").html('');
    $("#l_T_Genm_Persona_Juridica_IdRpt10").data("kendoMultiSelect").value('');
    $("#T_Mae_Tipo_Aeronave_pa10").data("kendoMultiSelect").value('');
    $("#T_Mae_AnoRPt10").data("kendoComboBox").value('');
    $("#MATRICULA").val('');
}
function fn_MostrarReporteHorasXAeronave() {

    if (validaReporteHorasXAeronave()) {
        var Id_Anio = $("#T_Mae_Ano").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().join();
        var Str_Matricula = $("#MATRICULA").val();
        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa").data("kendoMultiSelect").value() == "") 
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa").data("kendoMultiSelect").value().join();

        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRPT1',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                ,Id_Anio: Id_Anio
                , Str_Matricula: Str_Matricula
                , Id_TipoAeronave: Id_TipoAeronave
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report1").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }

}

function fn_ExportarReporteHorasXAeronave() {
    if (validaReporteHorasXAeronave()) {
        var Id_Anio = $("#T_Mae_Ano").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().join();
        var Str_Matricula = $("#MATRICULA").val();

        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa").data("kendoMultiSelect").value().join();


        var strRuta = "/RptParteMensualPA/ExporToExcelRPT1?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;
        strRuta += "&Str_Matricula=" + Str_Matricula;
        strRuta += "&Id_TipoAeronave=" + Id_TipoAeronave;

        console.log(strRuta);
        window.open(strRuta);

    }
}
 
function validaReporteHorasXAeronave() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_taglist l_T_Genm_Persona_Juridica_Id_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_Ano").data("kendoComboBox").value() == null || $("#T_Mae_Ano").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Ano_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Ano": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if (flg) {
        $("#divErrorReporte1").hide();
    }
    else {
        $("#divErrorReporte1").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte1"></ul>');
        errorAddJS("divErrorReporte1", "ulListaErrorReporte1", objData)
    }

    return flg;

}

function fn_MostrarReporteHorasXMotores() {

    if (validaReporteHorasXMotores()) {
        var Id_Anio = $("#T_Mae_AnoRPt9").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt9").data("kendoMultiSelect").value().join();
        var Str_Matricula = $("#MATRICULA_RPT9").val();
        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa9").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa9").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa9").data("kendoMultiSelect").value().join();

        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRPT9',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                , Id_Anio: Id_Anio
                , Str_Matricula: Str_Matricula
                , Id_TipoAeronave: Id_TipoAeronave
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report9").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }

}

function fn_ExportarReporteHorasXMotores() {
    if (validaReporteHorasXMotores()) {
        var Id_Anio = $("#T_Mae_AnoRPt9").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt9").data("kendoMultiSelect").value().join();
        var Str_Matricula = $("#MATRICULA_RPT9").val();

        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa9").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa9").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa9").data("kendoMultiSelect").value().join();


        var strRuta = "/RptParteMensualPA/ExportToExcelRPT9?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;
        strRuta += "&Str_Matricula=" + Str_Matricula;
        strRuta += "&Id_TipoAeronave=" + Id_TipoAeronave;

        console.log(strRuta);
        window.open(strRuta);

    }
}

function validaReporteHorasXMotores() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_IdRpt9").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_IdRpt9").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_IdRpt9_taglist l_T_Genm_Persona_Juridica_IdRpt9_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_IdRpt9": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_AnoRPt9").data("kendoComboBox").value() == null || $("#T_Mae_AnoRPt9").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_AnoRPt9_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_AnoRPt9": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if (flg) {
        $("#divErrorReporte9").hide();
    }
    else {
        $("#divErrorReporte9").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte9"></ul>');
        errorAddJS("divErrorReporte9", "ulListaErrorReporte9", objData)
    }

    return flg;

}


function fn_MostrarReporteHorasXHelices() {

    if (validaReporteHorasXHelices()) {
        var Id_Anio = $("#T_Mae_AnoRPt10").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt10").data("kendoMultiSelect").value().join();
        var Str_Matricula = $("#MATRICULA_RPT10").val();
        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa10").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa10").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa10").data("kendoMultiSelect").value().join();

        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRPT10',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                , Id_Anio: Id_Anio
                , Str_Matricula: Str_Matricula
                , Id_TipoAeronave: Id_TipoAeronave
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report10").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }

}

function fn_ExportarReporteHorasXHelices() {
    if (validaReporteHorasXHelices()) {
        var Id_Anio = $("#T_Mae_AnoRPt10").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt10").data("kendoMultiSelect").value().join();
        var Str_Matricula = $("#MATRICULA_RPT10").val();

        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa10").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa10").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa10").data("kendoMultiSelect").value().join();


        var strRuta = "/RptParteMensualPA/ExportToExcelRPT10?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;
        strRuta += "&Str_Matricula=" + Str_Matricula;
        strRuta += "&Id_TipoAeronave=" + Id_TipoAeronave;

        console.log(strRuta);
        window.open(strRuta);

    }
}

function validaReporteHorasXHelices() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_IdRpt10").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_IdRpt10").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_IdRpt10_taglist l_T_Genm_Persona_Juridica_IdRpt10_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_IdRpt10": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_AnoRPt10").data("kendoComboBox").value() == null || $("#T_Mae_AnoRPt10").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_AnoRPt10_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_AnoRPt10": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if (flg) {
        $("#divErrorReporte10").hide();
    }
    else {
        $("#divErrorReporte10").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte9"></ul>');
        errorAddJS("divErrorReporte10", "ulListaErrorReporte10", objData)
    }

    return flg;

}


function fn_MostrarResumenHorasdeVuelo() {

    if (validaResumenHorasAeronve()) {
        var Id_Anio = $("#T_Mae_AnoRPt2").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt2").data("kendoMultiSelect").value().join();

        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa2").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa2").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa2").data("kendoMultiSelect").value().join();


        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRPT2',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                , Id_Anio: Id_Anio
                , Id_TipoAeronave: Id_TipoAeronave
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report2").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}
//MANUEL
function fn_ExportarResumenHorasdeVuelo() {
    if (validaResumenHorasAeronve()) {
        var Id_Anio = $("#T_Mae_AnoRPt2").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt2").data("kendoMultiSelect").value().join();
        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa2").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa2").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa2").data("kendoMultiSelect").value().join();


        var strRuta = "/RptParteMensualPA/ExportToExcelRPT2?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;
        strRuta += "&Id_TipoAeronave=" + Id_TipoAeronave;

        console.log(strRuta);
        window.open(strRuta);
    }
}

function validaResumenHorasAeronve() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_IdRpt2").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_IdRpt2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_IdRpt2_taglist l_T_Genm_Persona_Juridica_IdRpt2_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_IdRpt2": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_AnoRPt2").data("kendoComboBox").value() == null || $("#T_Mae_AnoRPt2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_AnoRPt2_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_AnoRPt2": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if (flg) {
        $("#divErrorReporte2").hide();
    }
    else {
        $("#divErrorReporte2").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte2"></ul>');
        errorAddJS("divErrorReporte2", "ulListaErrorReporte2", objData)
    }

    return flg;

}


function validaParteMensualMotores() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_Id_RPT3").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_RPT3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_RPT3_taglist l_T_Genm_Persona_Juridica_Id_RPT3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_RPT3": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_Ano_RPT3").data("kendoComboBox").value() == null || $("#T_Mae_Ano_RPT3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Ano_RPT3_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Ano_RPT3": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if ($("#T_Mae_Mes_RPT3").data("kendoComboBox").value() == null || $("#T_Mae_Mes_RPT3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Mes_RPT3_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Mes_RPT3": [{ ErrorMessage: "Debe seleccionar el Mes" }] })
    }

    if (flg) {
        $("#divErrorReporte3").hide();
    }
    else {
        $("#divErrorReporte3").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte3"></ul>');
        errorAddJS("divErrorReporte3", "ulListaErrorReporte3", objData)
    }

    return flg;

}

function validaParteMensualHelices() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_Id_RPT5").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_RPT5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_RPT5_taglist l_T_Genm_Persona_Juridica_Id_RPT5_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_RPT5": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_Ano_RPT5").data("kendoComboBox").value() == null || $("#T_Mae_Ano_RPT5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Ano_RPT5_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Ano_RPT5": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if ($("#T_Mae_Mes_RPT5").data("kendoComboBox").value() == null || $("#T_Mae_Mes_RPT5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Mes_RPT5_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Mes_RPT5": [{ ErrorMessage: "Debe seleccionar el Mes" }] })
    }

    if (flg) {
        $("#divErrorReporte5").hide();
    }
    else {
        $("#divErrorReporte5").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte3"></ul>');
        errorAddJS("divErrorReporte5", "ulListaErrorReporte3", objData)
    }

    return flg;

}

function fn_MostrarParteMensualMotores() {
    if (validaParteMensualMotores()) {
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id_RPT3").data("kendoMultiSelect").value().join();
        var Id_Anio = $("#T_Mae_Ano_RPT3").data("kendoComboBox").value();
        var Id_Mes = $("#T_Mae_Mes_RPT3").data("kendoComboBox").value();
        var Str_Matricula = $("#MATRICULA_RPT3").val();

        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa3").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa3").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa3").data("kendoMultiSelect").value().join();
       

        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRPT3',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                , Id_Anio: Id_Anio
                , Id_Mes: Id_Mes
                , Str_Matricula: Str_Matricula
                , Id_TipoAeronave: Id_TipoAeronave
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report3").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }
}


function fn_ExportarParteMensualMotores()
{
    if (validaParteMensualMotores()) {
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id_RPT3").data("kendoMultiSelect").value().join();
        var Id_Anio = $("#T_Mae_Ano_RPT3").data("kendoComboBox").value();
        var Id_Mes = $("#T_Mae_Mes_RPT3").data("kendoComboBox").value();
        var Str_Matricula = $("#MATRICULA_RPT3").val();
        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa3").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa3").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa3").data("kendoMultiSelect").value().join();


        var strRuta = "/RptParteMensualPA/ExportToExcelRPT3?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;
        strRuta += "&Id_Mes=" + Id_Mes;
        strRuta += "&Str_Matricula=" + Str_Matricula;
        strRuta += "&Id_TipoAeronave=" + Id_TipoAeronave;

        console.log(strRuta);
        window.open(strRuta);
    }
}



function fn_MostrarParteMensualHelices() {
    if (validaParteMensualHelices()) {
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id_RPT5").data("kendoMultiSelect").value().join();
        var Id_Anio = $("#T_Mae_Ano_RPT5").data("kendoComboBox").value();
        var Id_Mes = $("#T_Mae_Mes_RPT5").data("kendoComboBox").value();
        var Str_Matricula = $("#MATRICULA_RPT5").val();

        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa5").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa5").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa5").data("kendoMultiSelect").value().join();


        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRPT5',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                , Id_Anio: Id_Anio
                , Id_Mes: Id_Mes
                , Str_Matricula: Str_Matricula
                , Id_TipoAeronave: Id_TipoAeronave
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report5").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }
}

function fn_ExportarParteMensualHelices() {
    if (validaParteMensualHelices()) {
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id_RPT5").data("kendoMultiSelect").value().join();
        var Id_Anio = $("#T_Mae_Ano_RPT5").data("kendoComboBox").value();
        var Id_Mes = $("#T_Mae_Mes_RPT5").data("kendoComboBox").value();
        var Str_Matricula = $("#MATRICULA_RPT5").val();
        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa5").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa5").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa5").data("kendoMultiSelect").value().join();


        var strRuta = "/RptParteMensualPA/ExportToExcelRPT5?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;
        strRuta += "&Id_Mes=" + Id_Mes;
        strRuta += "&Str_Matricula=" + Str_Matricula;
        strRuta += "&Id_TipoAeronave=" + Id_TipoAeronave;

        console.log(strRuta);
        window.open(strRuta);
    }
}

function validaParteMensualAeronaves() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_Id_RPT4").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_RPT4").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_RPT4_taglist l_T_Genm_Persona_Juridica_Id_RPT4_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_RPT4": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_Ano_RPT4").data("kendoComboBox").value() == null || $("#T_Mae_Ano_RPT4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Ano_RPT4_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Ano_RPT4": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if ($("#T_Mae_Mes_RPT4").data("kendoComboBox").value() == null || $("#T_Mae_Mes_RPT4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Mes_RPT4_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Mes_RPT4": [{ ErrorMessage: "Debe seleccionar el Mes" }] })
    }

    if (flg) {
        $("#divErrorReporte4").hide();
    }
    else {
        $("#divErrorReporte4").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte4"></ul>');
        errorAddJS("divErrorReporte4", "ulListaErrorReporte4", objData)
    }

    return flg;

}



function fn_MostrarParteMensualAeronave() {
    if (validaParteMensualAeronaves()) {
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id_RPT4").data("kendoMultiSelect").value().join();
        var Id_Anio = $("#T_Mae_Ano_RPT4").data("kendoComboBox").value();
        var Id_Mes = $("#T_Mae_Mes_RPT4").data("kendoComboBox").value();
        var Str_Matricula = $("#MATRICULA_RPT4").val();

        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa4").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa4").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa4").data("kendoMultiSelect").value().join();


        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRPT4',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                , Id_Anio: Id_Anio
                , Id_Mes: Id_Mes
                , Str_Matricula: Str_Matricula
                , Id_TipoAeronave: Id_TipoAeronave
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report4").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }
}


function fn_ExportarParteMensualAeronave() {
    if (validaParteMensualAeronaves()) {
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_Id_RPT4").data("kendoMultiSelect").value().join();
        var Id_Anio = $("#T_Mae_Ano_RPT4").data("kendoComboBox").value();
        var Id_Mes = $("#T_Mae_Mes_RPT4").data("kendoComboBox").value();
        var Str_Matricula = $("#MATRICULA_RPT4").val();
        var Id_TipoAeronave = "";

        if ($("#T_Mae_Tipo_Aeronave_pa4").data("kendoMultiSelect").value() == null || $("#T_Mae_Tipo_Aeronave_pa4").data("kendoMultiSelect").value() == "")
            Id_TipoAeronave = "0";
        else
            Id_TipoAeronave = $("#T_Mae_Tipo_Aeronave_pa4").data("kendoMultiSelect").value().join();

        var strRuta = "/RptParteMensualPA/ExporToExcelRPT4?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;
        strRuta += "&Id_Mes=" + Id_Mes;
        strRuta += "&Str_Matricula=" + Str_Matricula;
        strRuta += "&Id_TipoAeronave=" + Id_TipoAeronave;

        console.log(strRuta);
        window.open(strRuta);
    }
}

function fn_MostrarReporteHorasXMotor() {

    if (validaReporteHorasXMotor()) {
        var Id_Anio = $("#T_Mae_AnoRPt7").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt7").data("kendoMultiSelect").value().join();        
        
        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRptHoraMotor',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                , Id_Anio: Id_Anio
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report7").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }

}

function validaReporteHorasXMotor() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_IdRpt7").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_IdRpt7").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_IdRpt7_taglist l_T_Genm_Persona_Juridica_IdRpt7_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_IdRpt7": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_AnoRPt7").data("kendoComboBox").value() == null || $("#T_Mae_AnoRPt7").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_AnoRPt7_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_AnoRPt7": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if (flg) {
        $("#divErrorReporte7").hide();
    }
    else {
        $("#divErrorReporte7").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte7"></ul>');
        errorAddJS("divErrorReporte7", "ulListaErrorReporte7", objData)
    }

    return flg;

}

function fn_ExportarResumenHorasMotordeVuelo() {
    if (validaReporteHorasXMotor()) {
        var Id_Anio = $("#T_Mae_AnoRPt7").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt7").data("kendoMultiSelect").value().join();
       
        var strRuta = "/RptParteMensualPA/ExportToExcelRPT7?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;

        console.log(strRuta);
        window.open(strRuta);
    }
}

function fn_MostrarReporteHorasXHelice() {

    if (validaReporteHorasXHelice()) {
        var Id_Anio = $("#T_Mae_AnoRPt8").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt8").data("kendoMultiSelect").value().join();

        $.ajax({
            datatype: 'json',
            url: '/RptParteMensualPA/MostrarToExcelRptHoraHelice',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Persona_Juridica: Id_Persona_Juridica
                , Id_Anio: Id_Anio
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report8").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }

}

function validaReporteHorasXHelice() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_IdRpt8").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_IdRpt8").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_IdRpt8_taglist l_T_Genm_Persona_Juridica_IdRpt8_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_IdRpt8": [{ ErrorMessage: "Debe Seleccionar almenos una empresa" }] })
    }

    if ($("#T_Mae_AnoRPt8").data("kendoComboBox").value() == null || $("#T_Mae_AnoRPt8").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_AnoRPt8_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_AnoRPt8": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if (flg) {
        $("#divErrorReporte8").hide();
    }
    else {
        $("#divErrorReporte8").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte8"></ul>');
        errorAddJS("divErrorReporte8", "ulListaErrorReporte8", objData)
    }

    return flg;

}

function fn_ExportarResumenHorasHelicedeVuelo() {
    if (validaReporteHorasXHelice()) {
        var Id_Anio = $("#T_Mae_AnoRPt8").data("kendoComboBox").value();
        var Id_Persona_Juridica = $("#l_T_Genm_Persona_Juridica_IdRpt8").data("kendoMultiSelect").value().join();

        var strRuta = "/RptParteMensualPA/ExportToExcelRPT8?"
        strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
        strRuta += "&Id_Anio=" + Id_Anio;

        console.log(strRuta);
        window.open(strRuta);
    }
}
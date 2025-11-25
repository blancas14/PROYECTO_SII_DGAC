$(document).ready(function () {

    $(window).load(function () {

        $(".KCombo").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]"
        });

        $("#T_Mae_AnoRPT1").css("width", "100%").kendoComboBox({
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


        $("#T_Mae_Mes_RPT1").css("width", "100%").kendoComboBox({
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

        $("#T_Mae_AnoRPT2").css("width", "100%").kendoComboBox({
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


        $("#T_Mae_Mes_RPT2").css("width", "100%").kendoComboBox({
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

    });

    $("#btnMostrarRpt1").click(function () {
        fn_MostrarReporte1();
    });

    $("#btnLimpiarRpt1").click(function () {
        fn_LimpiarReporte1();
    });

    $("#btnExportarRpt1").click(function () {
        fn_ExportarReporte1();
    });

    $("#btnPrintPart1").click(function () {

        if (validaReporte1()) {

            var Id_Situacion = $("#CmbSituacion").data("kendoComboBox").value();
            var Id_Anio = $("#T_Mae_AnoRPT1").data("kendoComboBox").value();
            var Id_Mes = $("#T_Mae_Mes_RPT1").data("kendoComboBox").value();

            var url = $("#btnPrintPart1").attr("data-url") + '?Id_Situacion=' + Id_Situacion + '&Id_Anio=' + Id_Anio + '&Id_Mes=' + Id_Mes;

            var seccionModal = ".seccionModalReporte";
            var seccionContenedor = ".contenedorReporte";

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                    desbloqObject();
                    desbloqModal();
                },
                error: function (xhr, ajaxOptions, thrownError) {
                    desbloqObject();
                    desbloqModal();
                }
            });

        }
        
    });

    $("#btnPrintPart1O1").click(function () {
        if (validaReporte1()) {
            var Id_Situacion = $("#CmbSituacion").data("kendoComboBox").value();
            var Id_Anio = $("#T_Mae_AnoRPT1").data("kendoComboBox").value();
            var Id_Mes = $("#T_Mae_Mes_RPT1").data("kendoComboBox").value();

            $.ajax({
                datatype: 'json',
                url: '/FormularioH/VerReporteH1',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Id_Situacion: Id_Situacion
                    , Id_Anio: Id_Anio
                    , Id_Mes: Id_Mes
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);

                    if (!data.rpta) {
                    } else {
                        $("#div_Report1").html('');
                        ViewReport("div_Report1", data.beReporte);
                    }

                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
        }
    });


    $("#btnPrintPart2").click(function () {

        if (validaReporte1()) {
            var Id_Situacion = $("#CmbSituacion").data("kendoComboBox").value();
            var Id_Anio = $("#T_Mae_AnoRPT1").data("kendoComboBox").value();
            var Id_Mes = $("#T_Mae_Mes_RPT1").data("kendoComboBox").value();

            var url = $("#btnPrintPart2").attr("data-url") + '?Id_Situacion=' + Id_Situacion + '&Id_Anio=' + Id_Anio + '&Id_Mes=' + Id_Mes;

            var seccionModal = ".seccionModalReporte";
            var seccionContenedor = ".contenedorReporte";

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                    desbloqObject();
                    desbloqModal();
                },
                error: function (xhr, ajaxOptions, thrownError) {
                    desbloqObject();
                    desbloqModal();
                }
            });

        }

    });


    $("#btnPrintPart2O2").click(function () {
        if (validaReporte1()) {
            var Id_Situacion = $("#CmbSituacion").data("kendoComboBox").value();
            var Id_Anio = $("#T_Mae_AnoRPT1").data("kendoComboBox").value();
            var Id_Mes = $("#T_Mae_Mes_RPT1").data("kendoComboBox").value();

            $.ajax({
                datatype: 'json',
                url: '/FormularioH/VerReporteH2',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Id_Situacion: Id_Situacion
                    , Id_Anio: Id_Anio
                    , Id_Mes: Id_Mes
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);

                    if (!data.rpta) {
                    } else {
                        $("#div_Report1").html('');
                        ViewReport("div_Report1", data.beReporte);
                    }

                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
        }
    });

});

function fn_ExportarReporte1() {
    if (validaReporte1()) {
        var Id_Situacion = $("#CmbSituacion").data("kendoComboBox").value();
        var Id_Anio = $("#T_Mae_AnoRPT1").data("kendoComboBox").value();
        var Id_Mes = $("#T_Mae_Mes_RPT1").data("kendoComboBox").value();

        var strRuta = "/FormularioH/ExportToExcelRPT1?"
        strRuta += "Id_Situacion=" + Id_Situacion;
        strRuta += "&Id_Anio=" + Id_Anio;
        strRuta += "&Id_Mes=" + Id_Mes;

        window.open(strRuta);
    }
}


function fn_LimpiarReporte1() {
    $("#div_Report1").html('');
    $("#CmbSituacion").data("kendoComboBox").value('0');
    $("#T_Mae_AnoRPT1").data("kendoComboBox").value('');
    $("#T_Mae_Mes_RPT1").data("kendoComboBox").value('');
}


function fn_MostrarReporte1() {
    if (validaReporte1()) {
        $("#div_Report1").html('');
        var Id_Situacion = $("#CmbSituacion").data("kendoComboBox").value();
        var Id_Anio = $("#T_Mae_AnoRPT1").data("kendoComboBox").value();
        var Id_Mes = $("#T_Mae_Mes_RPT1").data("kendoComboBox").value();
        
        $.ajax({
            datatype: 'json',
            url: '/FormularioH/MostrarToExcelRPT1',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Situacion: Id_Situacion
                , Id_Anio: Id_Anio
                , Id_Mes: Id_Mes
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

function validaReporte1() {

    

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#CmbSituacion").data("kendoComboBox").value() == null || $("#CmbSituacion").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="CmbSituacion_listbox"]').parents("span").addClass("valError");
        objData.push({ "CmbSituacion": [{ ErrorMessage: "Debe seleccionar la Situacion" }] })
    }

    if ($("#T_Mae_AnoRPT1").data("kendoComboBox").value() == null || $("#T_Mae_AnoRPT1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_AnoRPT1_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_AnoRPT1": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if ($("#T_Mae_Mes_RPT1").data("kendoComboBox").value() == null || $("#T_Mae_Mes_RPT1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Mes_RPT1_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Mes_RPT1": [{ ErrorMessage: "Debe seleccionar el Mes" }] })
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

function validaReporte2() {

    $("#div_Report1").html('');

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#CmbSituacion2").data("kendoComboBox").value() == null || $("#CmbSituacion2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="CmbSituacion_listbox"]').parents("span").addClass("valError");
        objData.push({ "CmbSituacion": [{ ErrorMessage: "Debe seleccionar la Situacion" }] })
    }

    if ($("#T_Mae_AnoRPT2").data("kendoComboBox").value() == null || $("#T_Mae_AnoRPT2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_AnoRPT2_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_AnoRPT2": [{ ErrorMessage: "Debe seleccionar el Año" }] })
    }

    if ($("#T_Mae_Mes_RPT2").data("kendoComboBox").value() == null || $("#T_Mae_Mes_RPT2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="T_Mae_Mes_RPT2_listbox"]').parents("span").addClass("valError");
        objData.push({ "T_Mae_Mes_RPT2": [{ ErrorMessage: "Debe seleccionar el Mes" }] })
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

function ViewAeronaves(str1,str2,str3,str4, str5) {
    //bootbox.alert(str1+'-'+str2+'-'+str3+'-'+str4);

    var url = '/FormularioH/ListaAeronaves';
    var divModal = $(this).attr('data-div');
    var divContenedor = $(this).attr('data-contenedor');

    var seccionModal = ".seccionModal";
    var seccionContenedor = ".contenedor";

    if (divModal) {
        seccionModal = "#" + divModal;
    }

    if (divContenedor) {
        seccionContenedor = "#" + divContenedor;
    }

    $.ajax({
        url: url + '?str1=' + str1 + '&str2=' + str2 + '&str3=' + str3 + '&str4=' + str4 + '&str5=' + str5,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            desbloqObject();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });

}
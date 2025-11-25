$(document).ready(function () {

    $("#ID_PLAN_PRUEBA_SEGURIDAD_rpt1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report2").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

            }
        }
    });


    $("#btnGenerarReporte1").click(function () {
        fn_MostrarReporte1();
    });

    $("#btnExportarReporte1").click(function () {
        fn_ExportarReporte1();
    });


    $("#ID_PLAN_PRUEBA_SEGURIDAD_rpt2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $("#div_Report2").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

            }
        }
    });
        
    $("#btnExportarReporte2").click(function () {
        fn_ExportarReporte2();
    });

});

function fn_MostrarReporte1() {
    $("#div_Reporte1").html('');
    if (validaReporte1()) {
        $.ajax({
            datatype: 'json',
            url: '/RptPruebaSeguridad/rptRegistroPS',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Plan_Prueba_PS: $.trim($("#ID_PLAN_PRUEBA_SEGURIDAD_rpt1").data("kendoComboBox").value())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    $("#div_Reporte1").html(data.Str);
                    $("#div_Reporte1").show();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}

function fn_ExportarReporte1() {
    $("#div_Reporte1").html('');

    if (validaReporte1()) {

        var Id_Plan_Prueba_PS = $.trim($("#ID_PLAN_PRUEBA_SEGURIDAD_rpt1").data("kendoComboBox").value());
        
        var strRuta = "/RptPruebaSeguridad/rptExcelRegistroPS?"
        strRuta += "Id_Plan_Prueba_PS=" + Id_Plan_Prueba_PS;

        window.open(strRuta);
    }

}

function validaReporte1() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#ID_PLAN_PRUEBA_SEGURIDAD_rpt1").data("kendoComboBox").value() == null || $("#ID_PLAN_PRUEBA_SEGURIDAD_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PLAN_PRUEBA_SEGURIDAD_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PLAN_PRUEBA_SEGURIDAD_rpt1": [{ ErrorMessage: "Debe seleccionar el año" }] })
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

function fn_ExportarReporte2() {
    $("#div_Reporte2").html('');

    if (validaReporte2()) {

        var Id_Plan_Prueba_PS = $.trim($("#ID_PLAN_PRUEBA_SEGURIDAD_rpt2").data("kendoComboBox").value());

        var strRuta = "/RptPruebaSeguridad/rptExcelPlanPS?"
        strRuta += "Id_Plan_Prueba_PS=" + Id_Plan_Prueba_PS;

        window.open(strRuta);
    }

}

function validaReporte2() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#ID_PLAN_PRUEBA_SEGURIDAD_rpt2").data("kendoComboBox").value() == null || $("#ID_PLAN_PRUEBA_SEGURIDAD_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PLAN_PRUEBA_SEGURIDAD_rpt2_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PLAN_PRUEBA_SEGURIDAD_rpt2": [{ ErrorMessage: "Debe seleccionar el año" }] })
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
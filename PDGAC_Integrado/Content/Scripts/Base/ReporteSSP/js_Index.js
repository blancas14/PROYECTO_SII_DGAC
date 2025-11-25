$(document).ready(function () {

    $("#ID_PERSONA_JURIDICA_rpt1").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                fn_MostrarReporte1();
            }
        },
    });

    $("#ID_TIPO_SERVICIO_PA_rpt2").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                fn_MostrarReporte2();
            }
        },
    });

    $("#btnGenerarReporte1").click(function () {
        fn_MostrarReporte1();
    });

    $("#btnGenerarReporte2").click(function () {
        fn_MostrarReporte2();
    });
    
});

function fn_MostrarReporte1() {
    $("#div_Reporte1").html('');
    if (validaReporte1()) {
        $.ajax({
            type: 'POST',            
            url: '/ReporteSSP/DatosEmpresa?Index=' + $("#ID_PERSONA_JURIDICA_rpt1").val(),
            datatype: 'html',
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {                                
                $("#div_Reporte1").html(data);
                $("#div_Reporte1").show();
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}

function fn_MostrarReporte2() {
    $("#div_Reporte2").html('');
    if (validaReporte2()) {
        $.ajax({
            type: 'POST',
            url: '/ReporteSSP/DatosTipoServicio?Index=' + $("#ID_TIPO_SERVICIO_PA_rpt2").val(),
            datatype: 'html',
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $("#div_Reporte2").html(data);
                $("#div_Reporte2").show();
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


    if ($("#ID_PERSONA_JURIDICA_rpt1").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PERSONA_JURIDICA_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PERSONA_JURIDICA_rpt1": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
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

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#ID_TIPO_SERVICIO_PA_rpt2").data("kendoComboBox").value() == null || $("#ID_TIPO_SERVICIO_PA_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_SERVICIO_PA_rpt2_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_SERVICIO_PA_rpt2": [{ ErrorMessage: "Debe seleccionar el tipo de operación" }] })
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
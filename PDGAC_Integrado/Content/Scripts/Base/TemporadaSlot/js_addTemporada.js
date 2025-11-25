$(function () {

    
    $("#txtFechaI").css("width", "100%").kendoDatePicker();
    $("#txtFechaF").css("width", "100%").kendoDatePicker();
    

    

    $("#btnSaveTemporada").click(function () {

        if (valida()) {
            SaveTemporada();
        }
    });


});

$(document).on("change", "#txtFechaI", function () {

    var fechaInicial = $("#txtFechaI").data("kendoDatePicker").value();

    var fechaFinal = $("#txtFechaF").data("kendoDatePicker");
    fechaFinal.value(null);
    fechaFinal.min(fechaInicial);

});



function SaveTemporada() {

    var o_Temporada = {
        XID_TEMPORADA_SLOT: $("#XID_TEMPORADA_SLOT").val(),
        DESCRIPCION: $("#DESCRIPCION").val(),
        ABREVIATURA: $("#ABREVIATURA").val(),
        FECHA_INICIO: $("#txtFechaI").data("kendoDatePicker").value(),
        FECHA_FIN: $("#txtFechaF").data("kendoDatePicker").value(),
        FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
    };


    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/TemporadaSlot/SaveTemporada",
        contentType: "application/json",
        data: JSON.stringify(o_Temporada),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.Rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.Errors);
                desbloqObject();
            } else {
                $("#contenedor").modal('hide');
                window.location = "/TemporadaSlot/Index";
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}


function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val() == "") {
        flg = false;
        $("#DESCRIPCION").parents("span").addClass("valError");
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar una descripción" }] })
    }
    if ($("#ABREVIATURA").val() == "") {
        flg = false;
        $("#ABREVIATURA").parents("span").addClass("valError");
        objData.push({ "ABREVIATURA": [{ ErrorMessage: "Debe ingresar una abreviatura" }] })
    }
    if ($("#txtFechaI").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaI").parents("span").addClass("valError");
        objData.push({ "txtFechaI": [{ ErrorMessage: "Debe ingresar una fecha inicio válida" }] })
    }
    if ($("#txtFechaF").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaF").parents("span").addClass("valError");
        objData.push({ "txtFechaF": [{ ErrorMessage: "Debe ingresar una fecha fin válida" }] })
    }
    


    if (flg) {
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
    }

    return flg;
}

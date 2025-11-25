$(document).ready(function () {

    $("#btnEnviarCorreo").click(function () {

        if (validDatos()) {
            SaveCorreo();
        }
    });


});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    //if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
    //    flg = false;
    //    $("#txtFechaIni").parents("span").addClass("valError");
    //    objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha inicio valida" }] })
    //}
    //if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
    //    flg = false;
    //    $("#txtFechaFin").parents("span").addClass("valError");
    //    objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha fin valida" }] })
    //}

    if (flg) {
        $("#divErrorCorreo").hide();
    }
    else {
        $("#divErrorCorreo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCorreo"></ul>');
        errorAddJS("divErrorCorreo", "ulListaErrorCorreo", objData)
    }

    return flg;
}

function SaveCorreo() {


    var T_GENM_VUELO_PERTUBADOR = {
        ID_VUELO_PERTUBADOR: $("#ID_VUELO_PERTUBADOR").val(),
        ANIO_GEN: $("#ANIO_GEN").val(),
        NUMERO_GEN: $("#NUMERO_GEN").val()
    }
    console.log(T_GENM_VUELO_PERTUBADOR);


    $.ajax({
        datatype: 'json',
        url: '/PasajeroPertubador/SaveCorreo',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ objRegistro: T_GENM_VUELO_PERTUBADOR }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                bootbox.alert(data.errores);
                desbloqObject();
            } else {
                bootbox.alert("Se envio el documento con exito");
                cargarGrid();
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log(err);
        desbloqObject();
    });

}
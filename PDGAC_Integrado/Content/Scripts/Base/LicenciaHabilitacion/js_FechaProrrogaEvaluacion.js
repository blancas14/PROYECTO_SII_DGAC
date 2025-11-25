$(document).ready(function () {
    $("#FECHA_EXPEDICION").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_VENCIMIENTO").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_PROX_EVALUACION").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    //$("#FECHA_PRORROGA").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_VENCIMIENTO").data("kendoDatePicker").enable(false);

    var fecha = $("#FECHA_NEW_PRORROGA").val();
    var from = fecha.split("/")
    $("#FECHA_PRORROGA").css("width", "100%").kendoDatePicker({
        min: new Date(from[2], parseInt(from[1]) - 1, from[0])
    });

});


$("#btnRegistrarProrroga").bind("click", function () {

    //if (validFechaEvaluacion()) {

        var T_GENM_EVALUACION = {
            ID_EVALUACION_LIC: 0,
            FECHA_PRORROGA: $("#FECHA_PRORROGA").data("kendoDatePicker").value(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_EVALUACION_LIC: $("#XID_EVALUACION_LIC").val().trim()

        }

        console.log(T_GENM_EVALUACION);


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/LicenciaHabilitacion/SaveFechaProrroga',
            type: 'POST',
            data: JSON.stringify({ objEvaluacion: T_GENM_EVALUACION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorFechaEvaluacion", "ulListaErrorFechaEvaluacion", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    $("body").find("#gridLicencias").data('kendoGrid').dataSource.read();
                    $("body").find("#gridLicencias").data('kendoGrid').refresh();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    //}
});

function validFechaEvaluacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_PRORROGA").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PRORROGA").parents("span").addClass("valError");
        objData.push({ "FECHA_PRORROGA": [{ ErrorMessage: "Debe ingresar una fecha de prorrogación valida" }] })
    }

    if (flg) {
        $("#divErrorFechaEvaluacion").hide();
    }
    else {
        $("#divErrorFechaEvaluacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorFechaEvaluacion"></ul>');
        errorAddJS("divErrorFechaEvaluacion", "ulListaErrorFechaEvaluacion", objData)
    }

    return flg;
}
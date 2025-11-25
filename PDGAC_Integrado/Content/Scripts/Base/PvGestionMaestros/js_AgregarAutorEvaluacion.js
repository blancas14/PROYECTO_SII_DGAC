$(document).ready(function () {
    $("#XID_PV_AREA_EVALUACION").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    if ($("#XID_PV_AUTOR_EVALUACION").val().trim() == null || $("#XID_PV_AUTOR_EVALUACION").val().trim() == "") {
        $(`#XID_PV_AREA_EVALUACION`).data("kendoComboBox").enable(true);
    }
    else {
        $(`#XID_PV_AREA_EVALUACION`).data("kendoComboBox").enable(false);
    }
});

function ResetTextBox() {
    $("#NOMBRE_EVALUADOR").prop("readonly", false);
    $("#NOMBRE_EVALUADOR").val('');
    $("#NOMBRE_EVALUADOR").focus();
    $("#XID_USUARIO").val('');
    $("#div_InfoColaborador").hide();
}

function validDatosAutorEvaluacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_PV_AREA_EVALUACION").data("kendoComboBox").value() == null || $("#XID_PV_AREA_EVALUACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_PV_AREA_EVALUACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PV_AREA_EVALUACION": [{ ErrorMessage: "Debe seleccionar un Area de Evaluación" }] })
    }
    if ($("#XID_USUARIO").val() == null || $.trim($("#XID_USUARIO").val()) == "") {
        flg = false;
        $('#NOMBRE_EVALUADOR').addClass("valError");
        objData.push({ "NOMBRE_EVALUADOR": [{ ErrorMessage: "Debe seleccionar un colaborador" }] })
    }
    if (flg) {
        $("#divErrorAgregarEvaluacion").hide();
    }
    else {
        $("#divErrorAutorEvaluacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAutorEvaluacion"></ul>');
        errorAddJS("divErrorAutorEvaluacion", "ulListaErrorAutorEvaluacion", objData)
    }
    return flg;
}

$("#btnRegistrarAutorEvaluacion").bind("click", function () {
    if (validDatosAutorEvaluacion()) {
        var T_GENM_PV_AUTOR_EVALUACION = {
            XID_PV_AUTOR_EVALUACION: $("#XID_PV_AUTOR_EVALUACION").val().trim(),
            XID_PV_AREA_EVALUACION: $("#XID_PV_AREA_EVALUACION").data("kendoComboBox").value(),
            XID_USUARIO: $("#XID_USUARIO").val().trim(),
            FLG_ACTIVO: $('#FLG_ACTIVO').is(':checked') == true ? true : false
        }
        console.log(T_GENM_PV_AUTOR_EVALUACION);       
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PvGestionMaestros/SaveAutorEvaluacion',
            type: 'POST',
            data: JSON.stringify({ o_GENM_PV_AUTOR_EVALUACION: T_GENM_PV_AUTOR_EVALUACION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorAutorEvaluacion", "ulListaErrorAutorEvaluacion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridAutorEvaluacion();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });  
    }
});
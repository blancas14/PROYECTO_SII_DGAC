$(document).ready(function () {
    $("#_XID_GIRO").css("width", "100%").kendoComboBox({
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

    $("#_XID_AREA_EVALUACION").css("width", "100%").kendoComboBox({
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
});

function validDatosGiroAreaEvaluacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#_XID_GIRO").data("kendoComboBox").value() == null || $("#_XID_GIRO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="_XID_GIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "_XID_GIRO": [{ ErrorMessage: "Debe seleccionar el Giro" }] })
    }
    if ($("#_XID_AREA_EVALUACION").data("kendoComboBox").value() == null || $("#_XID_AREA_EVALUACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="_XID_AREA_EVALUACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "_XID_AREA_EVALUACION": [{ ErrorMessage: "Debe seleccionar una Area de Evaluación" }] })
    }
    if (flg) {
        $("#divErrorGiroAreaEvaluacion").hide();
    }
    else {
        $("#divErrorGiroAreaEvaluacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorGiroAreaEvaluacion"></ul>');
        errorAddJS("divErrorGiroAreaEvaluacion", "ulListaErrorGiroAreaEvaluacion", objData)
    }

    return flg;
}


$("#btnRegistrarGiroAreaEvaluacion").bind("click", function () {


    if (validDatosGiroAreaEvaluacion()) {

        var _value = $.trim($("#_XID_GIRO").data("kendoComboBox").value());

        var T_GENM_GIRO_AREA_EVALUACION = {
            ID_GIRO_AREA_EVALUACION: 0,
            XID_GIRO: $.trim($("#_XID_GIRO").data("kendoComboBox").value()),
            XID_AREA_EVALUACION: $.trim($("#_XID_AREA_EVALUACION").data("kendoComboBox").value()),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_GIRO_AREA_EVALUACION: $("#XID_GIRO_AREA_EVALUACION").val().trim()

        }

        console.log(T_GENM_GIRO_AREA_EVALUACION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/GiroAreaEvaluacion/SaveGiroAreaEvaluacion',
            type: 'POST',
            data: JSON.stringify({ objGiroAreaEvaluacion: T_GENM_GIRO_AREA_EVALUACION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorGiroAreaEvaluacion", "ulListaErrorGiroAreaEvaluacion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargaGiroAreaEvaluacion(_value);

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
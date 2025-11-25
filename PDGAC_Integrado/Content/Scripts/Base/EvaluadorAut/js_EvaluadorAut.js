$(document).ready(function () {

    $("#L_AreaEvaluadoraAUT").css("width", "100%").kendoComboBox({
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

function ResetTextBox() {
    $("#NOMBRE_EVALUADOR_AUT").prop("readonly", false);
    $("#NOMBRE_EVALUADOR_AUT").val('');
    $("#NOMBRE_EVALUADOR_AUT").focus();
    $("#XID_USUARIO").val('');
    $("#div_InfoColaborador").hide();
}


$("#btnRegistrarEvaluador").bind("click", function () {

    if (validDatosColaborador()) {

        var T_GENM_AUTOR_EVALUACION_AUT = {
            XID_AREA_EVALUACION_AUT: $("#L_AreaEvaluadoraAUT").data("kendoComboBox").value(),
            XID_USUARIO: $("#XID_USUARIO").val().trim(),
        }

        console.log(T_GENM_AUTOR_EVALUACION_AUT);
        
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EvaluadorAut/SaveColaboradorAUT',
            type: 'POST',
            data: JSON.stringify({ objColaboradorAUT: T_GENM_AUTOR_EVALUACION_AUT }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorEvaluador", "ulListaErrorEvaluador", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridEvaluadorAUt();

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


$("#btnUpdateEvaluador").bind("click", function () {

        var T_GENM_AUTOR_EVALUACION_AUT = {
            XID_AUTOR_EVALUACION_AUT: $("#XID_AUTOR_EVALUACION_AUT").val(),
            XID_USUARIO: $("#XID_USUARIO").val().trim(),
            FLG_ACTIVO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }

        console.log(T_GENM_AUTOR_EVALUACION_AUT);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EvaluadorAut/SaveColaboradorAUT',
            type: 'POST',
            data: JSON.stringify({ objColaboradorAUT: T_GENM_AUTOR_EVALUACION_AUT }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorEvaluador", "ulListaErrorEvaluador", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridEvaluadorAUt();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

});

function validDatosColaborador() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#L_AreaEvaluadoraAUT").data("kendoComboBox").value() == null || $("#L_AreaEvaluadoraAUT").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="L_AreaEvaluadoraAUT_listbox"]').parents("span").addClass("valError");
        objData.push({ "L_AreaEvaluadoraAUT": [{ ErrorMessage: "Debe seleccionar un Area de Evaluación" }] })
    }

    if ($("#XID_USUARIO").val() == null || $.trim($("#XID_USUARIO").val()) == "") {
        flg = false;
        $('#NOMBRE_EVALUADOR_AUT').addClass("valError");
        objData.push({ "NOMBRE_EVALUADOR_AUT": [{ ErrorMessage: "Debe seleccionar un colaborador" }] })
    }

    if (flg) {
        $("#divErrorEvaluador").hide();
    }
    else {
        $("#divErrorEvaluador").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEvaluador"></ul>');
        errorAddJS("divErrorEvaluador", "ulListaErrorEvaluador", objData)
    }

    return flg;
}
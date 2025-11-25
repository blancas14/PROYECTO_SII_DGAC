$(document).ready(function () {

    $("#XID_COORDINACION_TECNICA").css("width", "100%").kendoComboBox({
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

    $("#btnRegistrarDerivacion").click(function () {
        saveDerivacion();
    });

});

function saveDerivacion() {

    

    if (validDerivacion()) {

        var T_GENM_DERIVA_EVAL_PRACTICA = {            
            XID_COORDINACION_TECNICA: $("#XID_COORDINACION_TECNICA").val().trim(),
            OBSERVACION: $("#OBSERVACION_DERIVA").val().trim(),
            XID_EVAL_PRACTICA_ONLINE: $("#XID_EVAL_PRACTICA_ONLINE").val().trim()

        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EvalPracticaOnline/SaveDerivacion',
            type: 'POST',
            data: JSON.stringify({ objDerivacionEvaluacion: T_GENM_DERIVA_EVAL_PRACTICA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorRegistro", "ulListaErrorRegistro", data.errores);
                } else {
                    $("#contenedor").modal('hide');                    
                    $("#btnRepeat").click();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });


    }

}

function validDerivacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_COORDINACION_TECNICA").data("kendoComboBox").value() == null || $("#XID_COORDINACION_TECNICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_COORDINACION_TECNICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_COORDINACION_TECNICA": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#OBSERVACION_DERIVA").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION_DERIVA": [{ ErrorMessage: "Debe ingresar una observacion" }] })
    }
    if (flg) {
        $("#divErrorRegistro").hide();
    }
    else {
        $("#divErrorRegistro").html('<strong>No se puede grabar</strong><ul id="ulListaErrorRegistro"></ul>');
        errorAddJS("divErrorRegistro", "ulListaErrorRegistro", objData)
    }

    return flg;
}
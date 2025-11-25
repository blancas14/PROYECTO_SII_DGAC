$(document).ready(function () {

    $("#ID_ANO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XFECHA_LIMITE_MODIFICACION").css("width", "100%").kendoDatePicker();

    $("#btnRegistrar").click(function () {
        save();
    });

});


function save() {

    if (valida()) {

        var T_GENM_PLAN_MEDICO = {
            XID_PLAN_MEDICO: $("#XID_PLAN_MEDICO").val().trim(),
            ID_ANO: $("#ID_ANO").data("kendoComboBox").value(),
            ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").val().trim(),
            ID_ESTADO_PLAN_MEDICO: $("#ID_ESTADO_PLAN_MEDICO option:selected").val(),
            XFECHA_LIMITE_MODIFICACION: $("#XFECHA_LIMITE_MODIFICACION").val(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PlanMedico/SavePlanMedico',
            type: 'POST',
            data: JSON.stringify({ objPlanMedico: T_GENM_PLAN_MEDICO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    gridPlan();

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


function valida() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#ID_ANO").data("kendoComboBox").value() == null || $("#ID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#XFECHA_LIMITE_MODIFICACION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#XFECHA_LIMITE_MODIFICACION").parents("span").addClass("valError");
        objData.push({ "XFECHA_LIMITE_MODIFICACION": [{ ErrorMessage: "Debe ingresar la fecha límite de modificación" }] })        
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}
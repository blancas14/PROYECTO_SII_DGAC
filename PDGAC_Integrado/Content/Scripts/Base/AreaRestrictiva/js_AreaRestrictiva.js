$(document).ready(function () {

    $("#ID_COORDINACION_TECNICA").kendoComboBox({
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

});

function validDatosAreaRestrictiva() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorAreaRestrictiva").hide();
    }
    else {
        $("#divErrorAreaRestrictiva").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAreaRestrictiva"></ul>');
        errorAddJS("divErrorAreaRestrictiva", "ulListaErrorAreaRestrictiva", objData)
    }

    return flg;
}


$("#btnRegistrarAreaRestrictiva").bind("click", function () {


    if (validDatosAreaRestrictiva()) {


        var T_MAE_AREA_RESTRICTIVA_RAI = {
            ID_AREA_RESTRICTIVA_RAI: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_AREA_RESTRICTIVA_RAI: $("#XID_AREA_RESTRICTIVA_RAI").val().trim(),
            ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").val()

        }

        console.log(T_MAE_AREA_RESTRICTIVA_RAI);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/AreaRestrictiva/SaveAreaRestrictiva',
            type: 'POST',
            data: JSON.stringify({ oAreaRestrictiva: T_MAE_AREA_RESTRICTIVA_RAI }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorAreaRestrictiva", "ulListaErrorAreaRestrictiva", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridAreaRestrictiva();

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
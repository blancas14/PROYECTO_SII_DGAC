$(document).ready(function () {
    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });

});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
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


$("#btnRegistrar").bind("click", function () {


    if (validDatos()) {


        var T_MAE_INSTITUCION = {
            ID_INSTITUCION: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            ABREVIATURA: $("#ABREVIATURA").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            XID_INSTITUCION: $("#XID_INSTITUCION").val().trim()
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Institucion/SaveInstitucion',
            type: 'POST',
            data: JSON.stringify({ objRegistro: T_MAE_INSTITUCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorRegistro", "ulListaErrorRegistro", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    $('#gridRegistro').data('kendoGrid').dataSource.read();
                    $('#gridRegistro').data('kendoGrid').refresh();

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
$(document).ready(function () {


    $("#btnRegistrar").click(function () {
        save();
    });


});


function save() {

    if (valida()) {

        var T_MAE_NATURALEZA_VUELO = {
            XID_NATURALEZA_VUELO: $("#XID_NATURALEZA_VUELO").val().trim(),
            DESC_NATURALEZA_VUELO: $("#DESC_NATURALEZA_VUELO").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoNaturalezaVuelo/SaveNaturaleza',
            type: 'POST',
            data: JSON.stringify({ objNaturaleza: T_MAE_NATURALEZA_VUELO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGrid();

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


    if ($("#DESC_NATURALEZA_VUELO").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_NATURALEZA_VUELO": [{ ErrorMessage: "Debe ingresar la descripción" }] })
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
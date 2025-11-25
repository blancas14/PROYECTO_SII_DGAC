$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosAseguradora() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorColorOjo").hide();
    }
    else {
        $("#divErrorAseguradora").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAseguradora"></ul>');
        errorAddJS("divErrorAseguradora", "ulListaErrorAseguradora", objData)
    }

    return flg;
}


$("#btnRegistrarAseguradora").bind("click", function () {


    if (validDatosAseguradora()) {


        var T_GENM_COMPANIA_SEGUROS = {
            ID_COMPANIA_SEGUROS: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XCOMPANIA_SEGUROS: $("#XCOMPANIA_SEGUROS").val().trim()

        }

        console.log(T_GENM_COMPANIA_SEGUROS);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Aseguradora/SaveAseguradora',
            type: 'POST',
            data: JSON.stringify({ objAseguradora: T_GENM_COMPANIA_SEGUROS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorAseguradora", "divErrorAseguradora", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridAseguradora();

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
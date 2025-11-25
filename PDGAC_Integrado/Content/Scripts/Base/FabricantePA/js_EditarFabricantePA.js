$(document).ready(function () {
    

    $("#btnAceptarFabricantePA").click(function () {

        if (validDatosFabricantePA()) {

            var oFABRICANTEPA = {
                ID_FABRICANTE_PA: $("#ID_FABRICANTE_PA").val(),
                XFABRICANTEPA: $("#XFABRICANTEPA").val(),
                DESCRIPCION: $("#DESCRIPCION").val(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
                FEC_REG: $("#FEC_REG").val(),
                ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
                FEC_ACT: $("#FEC_ACT").val()
            };
            //console.log(oFABRICANTEPA);
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/FabricantePA/SaveFabricantePA',
                type: 'POST',
                data: JSON.stringify({ oFABRICANTEPA: oFABRICANTEPA }),
                beforeSend: function () {

                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorFabricantePA", "ulListaErrorFabricantePA", data.errores);
                    } else {
                        $(".contenedor").modal('hide');
                        cargarGridFabricantePA($("#txtfiltro").val());
                    }
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
            });
        }
    });

});

function validDatosFabricantePA() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorFabricantePA").hide();
    }
    else {
        $("#divErrorFabricantePA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorFabricantePA"></ul>');
        errorAddJS("divErrorFabricantePA", "ulListaErrorFabricantePA", objData)
    }

    return flg;
}


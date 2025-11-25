$(document).ready(function () {
    $("#FEC_APRUEBA").kendoDatePicker();
    $("#FEC_APRUEBA").kendoMaskedTextBox({
        mask: "00/00/0000"
    });
});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#CODIGO").val().trim() == "") {
        flg = false;
        objData.push({ "CODIGO": [{ ErrorMessage: "Debe ingresar el código" }] })
    }
    if ($("#NTC").val().trim() == "") {
        flg = false;
        objData.push({ "NTC": [{ ErrorMessage: "Debe ingresar la NTC" }] })
    }
    if ($("#FEC_APRUEBA").val().trim() == "" || $("#FEC_APRUEBA").data("kendoDatePicker").value() == null || $("#FEC_APRUEBA").val() == '01/01/1900') {
        flg = false;
        $("#FEC_APRUEBA").parents("span").addClass("valError");
        objData.push({ "FEC_APRUEBA": [{ ErrorMessage: "Debe ingresar la Fecha de Aprobación" }] })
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


$("#btnRegistrar").bind("click", function () {


    if (validDatos()) {


        var T_GENM_FORMATO_LISTA_EVA_RPAS = {
            ID_FORMATO_LISTA: 0,
            CODIGO: $("#CODIGO").val().trim(),
            NTC: $("#NTC").val().trim(),
            FEC_APRUEBA: $("#FEC_APRUEBA").data("kendoDatePicker").value(),
            FLG_COPIA_FORMATO: $('#FLG_COPIA_FORMATO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_FORMATO_LISTA: $("#XID_FORMATO_LISTA").val().trim()

        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/CheckListRPAS/SaveFormato',
            type: 'POST',
            data: JSON.stringify({ objFormato: T_GENM_FORMATO_LISTA_EVA_RPAS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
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
});
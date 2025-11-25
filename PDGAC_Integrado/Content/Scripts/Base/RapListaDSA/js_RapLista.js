$(document).ready(function () {

    $("#XID_TIPO_SUSTENTO").kendoComboBox({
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
        },
    });

    $("#btnRegistrarRap").click(function () {
        saveRap();
    });


});


function saveRap() {

    if (validRap()) {

        var T_GENM_RAP_LISTA_DSA = {
            XID_RAP_LISTA_DSA: $("#XID_RAP_LISTA_DSA").val().trim(),
            DESCRIPCION_RAP: $("#DESCRIPCION_RAP").val().trim(),
            XID_TIPO_SUSTENTO: $("#XID_TIPO_SUSTENTO").val(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/RapListaDSA/SaveRapLista',
            type: 'POST',
            data: JSON.stringify({ objRapLista: T_GENM_RAP_LISTA_DSA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridRap();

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


function validRap() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#DESCRIPCION_RAP").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_RAP": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#XID_TIPO_SUSTENTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_SUSTENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_SUSTENTO": [{ ErrorMessage: "Debe seleccionar un tipo sustento " }] })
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
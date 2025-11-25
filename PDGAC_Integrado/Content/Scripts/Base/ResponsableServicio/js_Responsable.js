$(document).ready(function () {

});

function validDatosResponsable() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_USUARIO").val() == null || $.trim($("#XID_USUARIO").val()) == "") {
        flg = false;
        $('#NOMBRE_RESPONSABLE').addClass("valError");
        objData.push({ "NOMBRE_RESPONSABLE": [{ ErrorMessage: "Debe seleccionar un colaborador" }] })
    }

    if ($("#L_Panel_Servicio").data("kendoComboBox").value() == null || $("#L_Panel_Servicio").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="L_Panel_Servicio_listbox"]').parents("span").addClass("valError");
        objData.push({ "L_Panel_Servicio": [{ ErrorMessage: "Debe seleccionar el servicio" }] })
    }

    if ($("#XID_TIPO_REGISTRO_SERVICIO").data("kendoComboBox").value() == null || $("#XID_TIPO_REGISTRO_SERVICIO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_REGISTRO_SERVICIO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_REGISTRO_SERVICIO": [{ ErrorMessage: "Debe seleccionar el tipo de atención" }] })
    }
    

    if (flg) {
        $("#divErrorResponsable").hide();
    }
    else {
        $("#divErrorResponsable").html('<strong>No se puede grabar</strong><ul id="ulListaErrorResponsable"></ul>');
        errorAddJS("divErrorResponsable", "ulListaErrorResponsable", objData)
    }

    return flg;
}


$("#btnRegistrarResponsable").bind("click", function () {

    if (validDatosResponsable()) {

        var T_GENM_RESPONSABLE_SERVICIO = {
            XID_RESPONSABLE_SERVICIO: $("#XID_RESPONSABLE_SERVICIO").val().trim(),
            XID_USUARIO: $("#XID_USUARIO").val().trim(),
            XID_PANEL_SERVICIO: $("#L_Panel_Servicio").data("kendoComboBox").value(),
            XID_TIPO_REGISTRO_SERVICIO: $("#XID_TIPO_REGISTRO_SERVICIO").data("kendoComboBox").value(),
            FLG_ACTIVO: $('#FLG_ACTIVO').is(':checked') == true ? true : false,
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ResponsableServicio/SaveResponsable',
            type: 'POST',
            data: JSON.stringify({ objResponsable: T_GENM_RESPONSABLE_SERVICIO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorResponsable", "ulListaErrorResponsable", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridResponsable();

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

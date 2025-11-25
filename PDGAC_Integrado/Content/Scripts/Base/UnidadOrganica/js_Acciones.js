$(document).ready(function () {

    $("#XID_ESTADO_INFRACCION").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_ESTADO_INFRACCION",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });


});


function validDatosAccion() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#TXT_UNIDAD_ACCION").val().trim() == "") {
        flg = false;
        objData.push({ "TXT_UNIDAD_ACCION": [{ ErrorMessage: "Debe Ingresar una descripcion para la accion" }] })
    }

    if ($("#XID_ESTADO_INFRACCION").data("kendoComboBox").value() == null || $("#XID_ESTADO_INFRACCION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ESTADO_INFRACCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ESTADO_INFRACCION": [{ ErrorMessage: "Debe asociar un estado" }] })
    }

    if (flg) {
        $("#divErrorAccion").hide();
    }
    else {
        $("#divErrorAccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAccion"></ul>');
        errorAddJS("divErrorAccion", "ulListaErrorAccion", objData)
    }

    return flg;

}

$("#btnRegistrarAccion").bind("click", function () {
    if (validDatosAccion()) {

        var T_MAE_UNIDAD_ACCION = {
            ID_UNIDAD_ACCION: 0,
            XID_UNIDAD_ACCION: $("#XID_UNIDAD_ACCION").val(),
            XID_UNIDAD_ORGANICA: $("#XID_UNIDAD_ORGANICAA").val(),
            XID_ESTADO_INFRACCION: $("#XID_ESTADO_INFRACCION").val(),
            TXT_UNIDAD_ACCION: $("#TXT_UNIDAD_ACCION").val(),
            DESCRIPCION: $("#TXT_UNIDAD_ACCION").val(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FECH_REG: null,
            ID_USUARIO_ACT: null,
            FECH_ACT: null
        }

        console.log(T_MAE_UNIDAD_ACCION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/UnidadOrganica/SaveAccion',
            type: 'POST',
            data: JSON.stringify({ objUnidadAccion: T_MAE_UNIDAD_ACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                var cont = 0;
                $.each(data.errores, function () {
                    cont++;
                });

                if (cont > 0) {
                    errorAddModelo("divErrorAccion", "ulListaErrorAccion", data.errores);
                }
                else {
                    $("#contenedor2").modal('hide');
                    //RECARMOS LA GRILLA
                    cargarGridUnidadAccion();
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
$(document).ready(function () {
    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });

    $("#XID_CONDICION_LABORAL").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_CONDICION_LABORAL").data("kendoComboBox").value() == null || $("#XID_CONDICION_LABORAL").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_CONDICION_LABORAL_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CONDICION_LABORAL": [{ ErrorMessage: "Debe seleccionar una condición laboral" }] })
    }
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


        var T_MAE_TIPO_CONTRATO = {
            ID_TIPO_CONTRATO: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            FLG_VACACIONES: $('#FLG_VACACIONES').is(':checked') == true ? true : false,
            XID_TIPO_CONTRATO: $("#XID_TIPO_CONTRATO").val().trim(),
            XID_CONDICION_LABORAL: $("#XID_CONDICION_LABORAL").data("kendoComboBox").value()
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoContrato/SaveTipoContrato',
            type: 'POST',
            data: JSON.stringify({ objRegistro: T_MAE_TIPO_CONTRATO }),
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
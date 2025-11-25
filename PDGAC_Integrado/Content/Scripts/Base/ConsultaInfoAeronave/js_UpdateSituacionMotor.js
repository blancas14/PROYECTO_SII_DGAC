$(document).ready(function () {
    $("#XID_SISTEMA_PROPULSION").css("width", "100%").kendoComboBox({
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


    $("#btnUpdatesistemaPropulsion").click(function () {
        if (ValidaUpdate()) {
            var T_GENM_MOTOR_AERONAVE_PA = {
                XAERONAVE_PA: $("#XAERONAVE_PA").val(),
                XMOTOR_AERONAVE_PA: $("#XMOTOR_AERONAVE_PA").val(),
                XID_PROPULSION: $("#XID_SISTEMA_PROPULSION").data("kendoComboBox").value()
            }

            $.ajax({
                datatype: 'json',
                url: '/ConsultaInfoAeronave/UpdateSistemaPropulsion',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    o_GENM_MOTOR_AERONAVE_PA: T_GENM_MOTOR_AERONAVE_PA
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorUpdate", "ulListaErrorUpdate", data.errores);
                    } else {

                        $(".contenedor").modal('hide');

                        $form = $("#form0");
                        $form.submit();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });


        }


    });

});

function ValidaUpdate() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_SISTEMA_PROPULSION").data("kendoComboBox").value() == null || $("#XID_SISTEMA_PROPULSION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_SISTEMA_PROPULSION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_SISTEMA_PROPULSION": [{ ErrorMessage: "Debe seleccionar el tipo de Sistema" }] })
    }

    if (flg) {
        $("#divErrorUpdate").hide();
    }
    else {
        $("#divErrorUpdate").html('<strong>No se puede grabar</strong><ul id="ulListaErrorUpdate"></ul>');
        errorAddJS("divErrorUpdate", "ulListaErrorUpdate", objData)
    }

    return flg;

}
$(document).ready(function () {
    CargarDatosKendoUi();

    if ($("#XFLG_SUSPENCION").val() == "0") {
        $("#btnSuspender").show();
        $("#btnActivar").hide();
    } else {
        $("#btnSuspender").hide();
        $("#btnActivar").show();
    }


});

function CargarDatosKendoUi() {


    $("#NRO_ORDEN").kendoNumericTextBox({
        format: "0",
        min: 1,
        max: 9,
        change: onChangeNumeric,
        spin: onSpinNumeric

        //step: 1
    });

    $("#ID_PERSONA_JURIDICA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
}

$("#btnSuspender").bind("click", function () {
    modalAjaxRequestGet2($(this).attr("data-url"), "", "", "Id_Licencia=" + $('#XID_LICENCIA').val() + "&Id_Habilitacion" + $('#XID_HABILITACION_LIC').val());
});

$("#btnActivar").bind("click", function () {
    bootbox.confirm("¿Esta seguro que desea Activar la Habilitación?", function (res) {
        if (res) {

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/LicenciaHabilitacion/ActivarHabilitacion',
                type: 'POST',
                data: JSON.stringify({ Id_Habilitacion: $('#XID_HABILITACION_LIC').val() }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorHabilitacion", "ulListaErrorHabilitacion", data.errores);
                    } else {
                        bootbox.alert("La Activación de la Habilitación se realizó con éxito", function () {
                            $("#btnSuspender").show();
                            $("#btnActivar").hide();
                            $("body").find("#gridLicencias").data('kendoGrid').dataSource.read();
                            $("body").find("#gridLicencias").data('kendoGrid').refresh();
                        });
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
});

$("#btnRegistrarHabilitacion").bind("click", function () {

    if (validDatosHabilitacion()) {
        var T_GENM_HABILITACION = {
                ID_HABILITACION_LIC: 0,
                OBSERVACION: $("#OBSERVACION").val().trim(),
                NRO_ORDEN: $("#NRO_ORDEN").data("kendoNumericTextBox").value(),
                ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value(),
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XID_HABILITACION_LIC: $("#XID_HABILITACION_LIC").val().trim(),
                XID_LICENCIA: $("#XID_LICENCIA").val().trim()
            
            }

        console.log(T_GENM_HABILITACION);


            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/LicenciaHabilitacion/SaveHabilitacion',
                type: 'POST',
                data: JSON.stringify({ objHabilitacion: T_GENM_HABILITACION }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorHabilitacion", "ulListaErrorHabilitacion", data.errores);
                    } else {
                        $("#contenedor").modal('hide');
                        $("body").find("#gridLicencias").data('kendoGrid').dataSource.read();
                        $("body").find("#gridLicencias").data('kendoGrid').refresh();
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

function onChangeNumeric() {
    console.log("Change :: " + this.value());
    if (this.value() == 6 || this.value() == 7 || this.value() == 8) {
        $("#NRO_ORDEN").val(9);
    }


}

function onSpinNumeric() {
    console.log("Spin :: " + this.value());
    if (this.value() == 6 || this.value() == 7 || this.value() == 8) {
        $("#NRO_ORDEN").val(9);
    }
}


function validDatosHabilitacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#NRO_ORDEN").data("kendoNumericTextBox").value() == "" || $("#NRO_ORDEN").data("kendoNumericTextBox").value() == null) {
        flg = false;
        $('[aria-owns="NRO_ORDEN"]').parents("span").addClass("valError");
        objData.push({ "NRO_ORDEN": [{ ErrorMessage: "Debe ingresar el número de orden" }] })
    }

    if ($("#NRO_ORDEN").data("kendoNumericTextBox").value() == "6" || $("#NRO_ORDEN").data("kendoNumericTextBox").value() == "7" || $("#NRO_ORDEN").data("kendoNumericTextBox").value() == "8") {
        flg = false;
        $('[aria-owns="NRO_ORDEN"]').parents("span").addClass("valError");
        objData.push({ "NRO_ORDEN": [{ ErrorMessage: "El número de orden no debe ser 6, 7 ó 8" }] })
    }

    if (flg) {
        $("#divErrorHabilitacion").hide();
    }
    else {
        $("#divErrorHabilitacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorHabilitacion"></ul>');
        errorAddJS("divErrorHabilitacion", "ulListaErrorHabilitacion", objData)
    }

    return flg;
}
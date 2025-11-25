$(document).ready(function () {

    $("#FECHA_ACREDITACION").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_EXAMEN").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();

    $("#XOPERADOR").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
                $("#TIPO_DOCUMENTO").val('');
                $("#NUMERO_DOCUMENTO").val('');
                $("#NOMBRE_OPERADOR").val('');
                $("#XID_OPERADOR_DRONES").val('');
            }
            else {
                if ($.trim($("#XOPERADOR").data("kendoComboBox").value()) != "" && $("#XOPERADOR").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Drones/OptenerOperador',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XOPERADOR: $.trim($("#XOPERADOR").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorOperador", "ulListaErrorOperador", data.errores);
                            } else {
                                var o_GENM_OPERADOR_DRONES = data.o_GENM_OPERADOR_DRONES;

                                $("#TIPO_DOCUMENTO").val(o_GENM_OPERADOR_DRONES.TIPO_DOCUMENTO);
                                $("#NUMERO_DOCUMENTO").val(o_GENM_OPERADOR_DRONES.NUMERO_DOCUMENTO);
                                $("#NOMBRE_OPERADOR").val(o_GENM_OPERADOR_DRONES.NOMBRE_OPERADOR);
                                $("#XID_OPERADOR_DRONES").val(o_GENM_OPERADOR_DRONES.XID_OPERADOR_DRONES);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    $("#TIPO_DOCUMENTO").val('');
                    $("#NUMERO_DOCUMENTO").val('');
                    $("#NOMBRE_OPERADOR").val('');
                    $("#XID_OPERADOR_DRONES").val('');
                }
            }

        },
    });

    if ($("#XNUMERO_ACREDITACION").val() === " ") {

    } else {
        $("#XOPERADOR").data("kendoComboBox").enable(false);
    }
});



$("#btnRegistrarAcreditacion").bind("click", function () {
    if (validDatosAcreditacion()) {

        var T_GENM_ACREDITACION = {
            NUMERO_ACREDITACION: 0,
            NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val().trim(),
            FECHA_ACREDITACION: $("#FECHA_ACREDITACION").data("kendoDatePicker").value(),
            //NUMERO_TARJETA: $("#NUMERO_TARJETA").val().trim(),
            //NOTA_EXAMEN: $("#NOTA_EXAMEN").val().trim(),
            //FECHA_EXAMEN: $("#FECHA_EXAMEN").data("kendoDatePicker").value(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            XNUMERO_ACREDITACION: $("#XNUMERO_ACREDITACION").val().trim()        
        }



        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Drones/SaveAcreditacionr',
            type: 'POST',
            data: JSON.stringify({ objAcreditacion: T_GENM_ACREDITACION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorOperador", "ulListaErrorOperador", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    CargarGridAcreditacion();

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



function validDatosAcreditacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XNUMERO_ACREDITACION").val() === " ") {
        if ($("#XOPERADOR").data("kendoComboBox").value() == null || $("#XOPERADOR").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XOPERADOR_listbox"]').parents("span").addClass("valError");
            objData.push({ "XOPERADOR": [{ ErrorMessage: "Debe seleccionar un operador" }] })
        }
    } 


    
    if (isDate($("#FECHA_ACREDITACION").val()) == false) {
        flg = false;
        $("#FECHA_ACREDITACION").parents("span").addClass("valError");
        objData.push({ "FECHA_ACREDITACION": [{ ErrorMessage: "Debe ingresar una fecha de acreditación válida" }] })
    }

    if (flg) {
        $("#divErrorOperador").hide();
    }
    else {
        $("#divErrorOperador").html('<strong>No se puede grabar</strong><ul id="ulListaErrorOperador"></ul>');
        errorAddJS("divErrorOperador", "ulListaErrorOperador", objData)
    }

    return flg;
}


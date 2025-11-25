$(document).ready(function () {

});

$(function () {


    $("#FEC_PAGO").css("width", "100%").kendoDatePicker();

    $("#XID_TIPO_DOC_REC").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_ANO_REC").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XANO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_TIPO_PAGO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_PAGO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            else {
                if ($.trim($("#XID_TIPO_PAGO").data("kendoComboBox").value()) != "" && $("#XID_TIPO_PAGO").data("kendoComboBox").value() != null) {
                    var xid_tipo_pago = $("#XID_TIPO_PAGO").val();
                    $.ajax({
                        url: 'EvaluaTipoPago',
                        data: {
                            xid_tipo_pago: xid_tipo_pago
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            desbloqObject();
                            console.log(data);
                            $("#PORC_BENEFICIO").val(data);
                            RealizaCalculo();
                        }
                    });

                }
                else {
                    $("#MONTO_PAGO").val('0');
                }

            }
        },
    });


});


function RealizaCalculo() {
    var porc = parseFloat($("#PORC_BENEFICIO").val());
    var monto = parseFloat($("#MONTO_NOTIF").val());
    console.log(porc);
    console.log(monto);
    $('#MONTO_PAGO').val(Math.round((monto * (100 - porc) / 100) * 100) / 100).autoNumeric();

}


$("#bntSaveProntoPago").bind("click", function () {
    if (validDatosProntoPago()) {

        var T_GEND_DISPOSICION_INFRACCION = {

            XID_DISPOSICION_INFRACCION: $("#XID_DISPOSICION_INFRACCION").val(),
            XID_DETALLE_INFRACCION: $("#XID_DETALLE_INFRACCION_DIS").val(),

            XID_TIPO_DOC_REC: $("#XID_TIPO_DOC_REC").val(),
            NUM_DOC_REC: $("#NUM_DOC_REC").val(),
            XID_ANO_REC: $("#XID_ANO_REC").val(),

            MONTO_NOTIF: $("#MONTO_NOTIF").val(),
            XID_TIPO_PAGO: $("#XID_TIPO_PAGO").val(),
            MONTO_PAGO: $("#MONTO_PAGO").val(),

            NRO_RECIBO: $("#NRO_RECIBO").val(),
            FEC_PAGO: $("#FEC_PAGO").val(),
            PORC_BENEFICIO: $("#PORC_BENEFICIO").val(),

            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null

        }

        console.log(T_GEND_DISPOSICION_INFRACCION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/BandejaInfraccion/SaveProntoPago',
            type: 'POST',
            data: JSON.stringify({ objDisposicion: T_GEND_DISPOSICION_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDisposicionProntoPago", "ulListaDisposicionProntoPago", data.errores);
                } else {
                    $("#contenedor2").modal('hide');
                    cargarGridRuta();
                    bootbox.alert("Se actualizó con exito");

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


function validDatosProntoPago() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOC_REC").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_REC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_REC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_REC": [{ ErrorMessage: "Debe seleccionar el Tipo de documento" }] })
    }

    if ($("#NUM_DOC_REC").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC_REC": [{ ErrorMessage: "Debe Ingresar un numero de Documento" }] })
    }

    if (parseInt($("#NUM_DOC_REC").val()) == 0) {
        flg = false;
        objData.push({ "NUM_DOC_REC": [{ ErrorMessage: "El numero de documento no debe ser 0" }] })
    }

    if ($("#XID_ANO_REC").data("kendoComboBox").value() == null || $("#XID_ANO_REC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_REC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO_REC": [{ ErrorMessage: "Debe seleccionar el año del Documento" }] })
    }

    if ($("#XID_TIPO_PAGO").data("kendoComboBox").value() == null || $("#XID_TIPO_PAGO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_PAGO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_PAGO": [{ ErrorMessage: "Debe seleccionar el Tipo de pago" }] })
    }

    if ($("#MONTO_PAGO").val().trim() == "") {
        flg = false;
        objData.push({ "MONTO_PAGO": [{ ErrorMessage: "El Monto de Pago no debe de estar vacio" }] })
    }

    if (parseInt($("#MONTO_PAGO").val()) == 0) {
        flg = false;
        objData.push({ "MONTO_PAGO": [{ ErrorMessage: "El monto de pago no debe ser 0" }] })
    }

    if ($("#NRO_RECIBO").val() == "") {
        flg = false;
        objData.push({ "NRO_RECIBO": [{ ErrorMessage: "Debe Ingresar el nro de recibo" }] })
    }

    if ($("#FEC_PAGO").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_PAGO_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_PAGO": [{ ErrorMessage: "Debe Ingresar la Fecha de Pago" }] })
    }

    if (flg) {
        $("#divErrorDisposicionProntoPago").hide();
    }
    else {
        $("#divErrorDisposicionProntoPago").html('<strong>No se puede grabar</strong><ul id="ulListaDisposicionProntoPago"></ul>');
        errorAddJS("divErrorDisposicionProntoPago", "ulListaDisposicionProntoPago", objData)
    }

    return flg;
}

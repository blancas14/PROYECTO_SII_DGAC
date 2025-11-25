$(document).ready(function () {

});

$(function () {


    $("#FEC_PAGO").css("width", "100%").kendoDatePicker();

    $("#MONTO").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });

    $("#XID_TIPO_DOC").css("width", "100%").kendoComboBox({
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

    $("#XID_ANO").css("width", "100%").kendoComboBox({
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


});

$("#bntSaveRegistraPago").bind("click", function () {
    if (validDatosPagoCoactivo()) {

        var T_GEND_PAGOS_INFRACCION = {

            XID_PAGO_INFRACCION: $("#XID_PAGO_INFRACCION").val(),
            XID_DETALLE_INFRACCION: $("#XID_DETALLE_INFRACCION_PAGO").val(),

            XID_TIPO_DOC: $("#XID_TIPO_DOC").val(),
            NUM_DOC: $("#NUM_DOC").val(),
            XID_ANO: $("#XID_ANO").val(),
            NRO_RECIBO: $("#NRO_RECIBO").val(),
            MONTO: $("#MONTO").val(),
            FEC_PAGO: $("#FEC_PAGO").val(),

            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null

        }

        console.log(T_GEND_PAGOS_INFRACCION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/BandejaInfraccion/SaveProcesoPagoCoactivo',
            type: 'POST',
            data: JSON.stringify({ objDisposicion: T_GEND_PAGOS_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorPagoCoactivo", "ulListaPagoCoactivo", data.errores);
                } else {
                    $("#contenedor3").modal('hide');
                    cargarGridPagoCoactivo();
                    bootbox.alert("Se Guardo con exito el Pago");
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


function validDatosPagoCoactivo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOC").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC": [{ ErrorMessage: "Debe seleccionar el Tipo de documento" }] })
    }

    if ($("#NUM_DOC").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC": [{ ErrorMessage: "Debe Ingresar un numero de Documento" }] })
    }

    if (parseInt($("#NUM_DOC").val()) == 0) {
        flg = false;
        objData.push({ "NUM_DOC": [{ ErrorMessage: "El numero de documento no debe ser 0" }] })
    }

    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar el año del Documento" }] })
    }

    if ($("#NRO_RECIBO").val().trim() == "") {
        flg = false;
        objData.push({ "NRO_RECIBO": [{ ErrorMessage: "Debe Ingresar el numero del recibo" }] })
    }

    if ($("#MONTO").val().trim() == "") {
        flg = false;
        objData.push({ "MONTO": [{ ErrorMessage: "Debe Ingresar un monto" }] })
    }

    if (parseInt($("#MONTO").val()) == 0) {
        flg = false;
        objData.push({ "MONTO": [{ ErrorMessage: "El monto del recibo no debe ser 0" }] })
    }

    if ($("#FEC_PAGO").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_PAGO_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_PAGO": [{ ErrorMessage: "Debe Ingresar la Fecha del Pago " }] })
    }


    if (flg) {
        $("#divErrorPagoCoactivo").hide();
    }
    else {
        $("#divErrorPagoCoactivo").html('<strong>No se puede grabar</strong><ul id="ulListaPagoCoactivo"></ul>');
        errorAddJS("divErrorPagoCoactivo", "ulListaPagoCoactivo", objData)
    }

    return flg;
}


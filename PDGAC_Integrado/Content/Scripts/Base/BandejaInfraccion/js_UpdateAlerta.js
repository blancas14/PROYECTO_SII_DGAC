$(document).ready(function () {
    $(window).load(function () {
       
    });

    $("#l_XID_ALERTA").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    var maxLength = 250;
    $('#OBSERVACION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });

    $("#FEC_DESDE_U").kendoDatePicker();
    $("#FEC_DESDE_U").kendoMaskedTextBox({
        mask: "00/00/0000"
    });


    $("#btnRegistrarAlerta").click(function () {

        if (ValidaSaveAlerta()) {

            var o_T_GEND_CALENDARIO_ALERTA_JIAC = {
                ID_CALENDARIO_ALERTA: 0,
                XID_INFRACCION: $("#XID_INFRACCION").val(),
                XID_ALERTA: $("#l_XID_ALERTA").data("kendoComboBox").value(),
                FEC_DESDE: $("#FEC_DESDE_U").val(),
                OBSERVACION: $("#OBSERVACION").val(),
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XID_CALENDARIO_ALERTA: $("#XID_CALENDARIO_ALERTA").val()
            }

            console.log(o_T_GEND_CALENDARIO_ALERTA_JIAC);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/BandejaInfraccion/UpdateAlertaL',
                type: 'POST',
                data: JSON.stringify({
                    XID_CALENDARIO_ALERTA: o_T_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA,
                    XID_ALERTA: o_T_GEND_CALENDARIO_ALERTA_JIAC.XID_ALERTA,
                    FEC_DESDE: o_T_GEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE,
                    OBSERVACION: o_T_GEND_CALENDARIO_ALERTA_JIAC.OBSERVACION,
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    var cont = 0;
                    $.each(data.errores, function () {
                        cont++;
                    });
                    console.log(cont);

                    if (cont > 0) {
                        errorAddModelo("divErrorSaveAlerta", "ulListaErrorSaveAlerta", data.errores);
                    }
                    else {
                        $(".contenedor2").modal('hide');
                        $("#Calendar").fullCalendar("refetchEvents");
                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });



            /*
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/BandejaInfraccion/UpdateAlertaL',
                type: 'POST',
                data: JSON.stringify({
                    objAlertaJIAC: o_T_GEND_CALENDARIO_ALERTA_JIAC
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    var cont = 0;
                    $.each(data.errores, function () {
                        cont++;
                    });
                    console.log(cont);

                    if (cont > 0) {
                        errorAddModelo("divErrorSaveAlerta", "ulListaErrorSaveAlerta", data.errores);
                    }
                    else {
                        $(".contenedor2").modal('hide');
                        $("#Calendar").fullCalendar("refetchEvents");
                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });
            */


        }

    });



});



function ValidaSaveAlerta() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FEC_DESDE_U").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_DESDE_U").parents("span").addClass("valError");
        objData.push({ "FEC_DESDE_U": [{ ErrorMessage: "Debe ingresar una fecha valida para la Alerta" }] })
    }

    if ($("#l_XID_ALERTA").data("kendoComboBox").value() == null || $("#l_XID_ALERTA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_XID_ALERTA_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_XID_ALERTA": [{ ErrorMessage: "Debe seleccionar un tipo de alerta" }] })
    }

    if (flg) {
        $("#divErrorSaveAlerta").hide();
    }
    else {
        $("#divErrorSaveAlerta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorSaveAlerta"></ul>');
        errorAddJS("divErrorSaveAlerta", "ulListaErrorSaveAlerta", objData)
    }

    return flg;
}
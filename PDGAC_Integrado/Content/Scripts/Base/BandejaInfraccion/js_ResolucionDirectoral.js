$(document).ready(function () {
    $("#div_simulta").hide();
    $("#div_nomulta").hide();

    var str_anio = $("#FEC_EMISION_DIS").val();

    EvaluaUIT(str_anio);

    RealizaCalculo();
});

$(function () {

    $("#FEC_EMISION_DIS").css("width", "100%").kendoDatePicker();
    $("#FEC_EMISION_NOTI").css("width", "100%").kendoDatePicker();
    $("#FEC_NOTIFICACION_DIS").css("width", "100%").kendoDatePicker();

    $(".kComboBox").css("width", "100%").kendoComboBox();

    $("#CANT_UIT").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: '.' });
    
    /*$("#XID_TIPO_DOC_TRAMITE").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_DOC_TRAMITE",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });
    */
    $("#XID_ANO_TRAMITE").css("width", "100%").kendoComboBox({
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


    $("#XID_TIPO_DOC_NOTI").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_DOC_TRAMITE",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_ANO_NOTI").css("width", "100%").kendoComboBox({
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

    $("#XID_TIPO_SANCION").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_SANCION",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_TIEMPO_SANCION").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIEMPO_SANCION",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

});

$("#XID_TIPO_SANCION").change(function () {
    EvalueTipoSancion();
});

function EvalueTipoSancion() {

    var id_sancion = $("#XID_TIPO_SANCION").val();

    if (id_sancion.trim().length > 0)
    {
        $.ajax({
            url: 'EvaluaTipoSancion',
            data: { xid_tipo_sancion: id_sancion },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();

                var array = data.split("*");

                if (array[0] == "1") {
                    $("#div_simulta").show();
                    $("#div_nomulta").hide();
                    $("#id_detalle").val('0');
                }
                else {
                    $("#div_simulta").hide();
                    if (array[1] == "1") {
                        $("#div_nomulta").show();
                        $("#id_detalle").val('1');
                    }
                    else {
                        $("#id_detalle").val('0');
                        $("#div_nomulta").hide();
                    }
                }

            }
        });
    }
    else {
        $("#div_simulta").hide();
        $("#div_nomulta").hide();
    }

    



}

function IsMulta() {

    var resultado = true;
    var id_sancion = $("#XID_TIPO_SANCION").val();

    $.ajax({
        async: false,
        url: 'EvaluaTipoSancion',
        data: { xid_tipo_sancion: id_sancion },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            desbloqObject();

            var array = data.split('*');
            if (array[0] == '0')
                resultado = false;

        }
    });

    console.log(resultado)
    return resultado;

}

$("#FEC_EMISION_DIS").change(function () {
    var str_anio = $("#FEC_EMISION_DIS").val();

    EvaluaUIT(str_anio);
    RealizaCalculo();

});


$('#CANT_UIT').keyup(function (e) {
    RealizaCalculo();
});

function RealizaCalculo() {
    var val = $('#CANT_UIT').val();
    if (val.length == 0) {
        var cant = '0.00';
    } else {
        var cant = $('#CANT_UIT').val();
    }

    var cantidad = parseFloat(cant);
    var monto = parseFloat($('#MONTO_UIT').val());
    $('#MONTO_NOTIF').val(Math.round(cantidad * monto * 100) / 100).autoNumeric();

}


function EvaluaUIT(fecha) {

    $.ajax({
        url: 'EvaluaUIT',
        data: { str_fecha: fecha },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            var array = data.split('||');
            var xid_uit = array[0];
            var monto = array[1];
            desbloqObject();
            $("#MONTO_UIT").val(monto);
            $("#XID_UIT").val(xid_uit);
            
        }
    });
}

$("#bntSaveNotificacionRD").bind("click", function () {
    if (validDatosNotificacionRD()) {

        var T_GEND_DISPOSICION_INFRACCION = {

            XID_DISPOSICION_INFRACCION: $("#XID_DISPOSICION_INFRACCION").val(),
            XID_DETALLE_INFRACCION: $("#XID_DETALLE_INFRACCION_DIS").val(),
            /*XID_TIPO_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").val(),*/
            NUM_DOC_TRAMITE: $("#NUM_DOC_TRAMITE_DIS").val(),
            XANO: $("#XID_ANO_TRAMITE").val(),
            SEGMEN_DOC_TRAMITE: $("#SEGMEN_DOC_TRAMITE").val(),
            FEC_EMISION_DIS: $("#FEC_EMISION_DIS").val(),

            XID_TIPO_DOC_NOTI: $("#XID_TIPO_DOC_NOTI").val(),
            NUM_DOC_NOTI: $("#NUM_DOC_NOTI").val(),
            XID_ANO_NOTI: $("#XID_ANO_NOTI").val(),
            SEGMENT_DOC_NOTI: $("#SEGMENT_DOC_NOTI").val(),
            FEC_EMISION_NOTI: $("#FEC_EMISION_NOTI").val(),

            FEC_NOTIFICACION_DIS: $("#FEC_NOTIFICACION_DIS").val(),

            XID_TIPO_SANCION: $("#XID_TIPO_SANCION").val(),
            CANT_UIT: $("#CANT_UIT").val(),
            XID_UIT: $("#XID_UIT").val(),
            MONTO_NOTIF: $("#MONTO_NOTIF").val(),

            CANT_TIEMPO: $("#CANT_TIEMPO").val(),
            XID_TIEMPO_SANCION: $("#XID_TIEMPO_SANCION").val(),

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
            url: '/BandejaInfraccion/SaveNotificacionRD',
            type: 'POST',
            data: JSON.stringify({ objDisposicion: T_GEND_DISPOSICION_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDisposicionRD", "ulListaDisposicionRD", data.errores);
                } else {
                    $("#contenedor2").modal('hide');
                    cargarGridRuta();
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


function validDatosNotificacionRD() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    /*
    if ($("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_TRAMITE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_TRAMITE": [{ ErrorMessage: "Debe seleccionar el Tipo de documento" }] })
    }
    */

    if ($("#NUM_DOC_TRAMITE_DIS").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC_TRAMITE_DIS": [{ ErrorMessage: "Debe Ingresar un numero de Documento MMMM" }] })
    }

    if (parseInt($("#NUM_DOC_TRAMITE_DIS").val()) == 0) {
        flg = false;
        objData.push({ "NUM_DOC_TRAMITE_DIS": [{ ErrorMessage: "El numero de documento no debe ser 0" }] })
    }

    if ($("#XID_ANO_TRAMITE").data("kendoComboBox").value() == null || $("#XID_ANO_TRAMITE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_TRAMITE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO_TRAMITE": [{ ErrorMessage: "Debe seleccionar el año del Documento" }] })
    }

    if ($("#SEGMEN_DOC_TRAMITE").val().trim() == "") {
        flg = false;
        objData.push({ "SEGMEN_DOC_TRAMITE": [{ ErrorMessage: "Debe ingresar el segmento final del documento" }] })
    }

    if ($("#FEC_EMISION_DIS").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_EMISION_DIS_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_EMISION_DIS": [{ ErrorMessage: "Debe Ingresar la Fecha de Emision" }] })
    }


    if ($("#XID_TIPO_DOC_NOTI").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_NOTI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_NOTI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_NOTI": [{ ErrorMessage: "Debe seleccionar el Tipo de documento para la RD" }] })
    }

    if ($("#NUM_DOC_NOTI").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC_NOTI": [{ ErrorMessage: "Debe Ingresar un numero de Documento para la RD" }] })
    }

    if (parseInt($("#NUM_DOC_NOTI").val()) == 0) {
        flg = false;
        objData.push({ "NUM_DOC_NOTI": [{ ErrorMessage: "El numero de documento no debe ser 0 para la RD" }] })
    }

    if ($("#XID_ANO_NOTI").data("kendoComboBox").value() == null || $("#XID_ANO_NOTI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_NOTI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO_NOTI": [{ ErrorMessage: "Debe seleccionar el año del Documento para la RD" }] })
    }

    if ($("#SEGMENT_DOC_NOTI").val().trim() == "") {
        flg = false;
        objData.push({ "SEGMENT_DOC_NOTI": [{ ErrorMessage: "Debe ingresar el segmento final del documento de RD" }] })
    }

    if ($("#FEC_EMISION_NOTI").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_EMISION_NOTI_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_EMISION_NOTI": [{ ErrorMessage: "Debe Ingresar la Fecha de Emision" }] })
    }

    if ($("#FEC_NOTIFICACION_DIS").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_NOTIFICACION_DIS_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_NOTIFICACION_DIS": [{ ErrorMessage: "Debe Ingresar la Fecha de Notifcacion" }] })
    }

    if ($("#XID_TIPO_SANCION").data("kendoComboBox").value() == null || $("#XID_TIPO_SANCION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_SANCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_SANCION": [{ ErrorMessage: "Debe seleccionar el Tipo de Sancion" }] })
    }
    else
    {
        if (IsMulta()) {

            $("#CANT_TIEMPO").val('0');
            $("#XID_TIEMPO_SANCION").val('');

            if ($("#CANT_UIT").val().trim() == "") {
                flg = false;
                objData.push({ "CANT_UIT": [{ ErrorMessage: "Debe Ingresar una cantidad de UIT's" }] })
            }

            if (parseInt($("#CANT_UIT").val()) == 0) {
                flg = false;
                objData.push({ "CANT_UIT": [{ ErrorMessage: "La cantidad de UIT's no debe ser 0" }] })
            }

            if (parseInt($("#MONTO_UIT").val()) == 0) {
                flg = false;
                objData.push({ "MONTO_UIT": [{ ErrorMessage: "El monto para la UIT no puede ser 0" }] })
            }

            if (parseInt($("#MONTO_NOTIF").val()) == 0) {
                flg = false;
                objData.push({ "MONTO_NOTIF": [{ ErrorMessage: "El monto notificado no puede ser 0" }] })
            }
        }
        else {

            $("#CANT_UIT").val('0');
            $("#MONTO_UIT").val('0');
            $("#MONTO_NOTIF").val('0');
            $("#XID_UIT").val('0');

            //VERIFICAMOS SI TIENE DETALLE

            if ($("#id_detalle").val() == "1") {
                if (parseInt($("#CANT_TIEMPO").val()) == 0 ) {
                    flg = false;
                    objData.push({ "CANT_TIEMPO": [{ ErrorMessage: "La cantidad establecida para el tiempo no puede ser 0" }] })
                }
                if ($("#XID_TIEMPO_SANCION").data("kendoComboBox").value() == null || $("#XID_TIEMPO_SANCION").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="XID_TIEMPO_SANCION_listbox"]').parents("span").addClass("valError");
                    objData.push({ "XID_TIEMPO_SANCION": [{ ErrorMessage: "Debe seleccionar el Tipo de Tiempo" }] })
                }
            }
            else {
                $("#CANT_TIEMPO").val('0');
                $("#XID_TIEMPO_SANCION").val('');
            }


        }
    }
        
    

    if (flg) {
        $("#divErrorDisposicionRD").hide();
    }
    else {
        $("#divErrorDisposicionRD").html('<strong>No se puede grabar</strong><ul id="ulListaDisposicionRD"></ul>');
        errorAddJS("divErrorDisposicionRD", "ulListaDisposicionRD", objData)
    }

    return flg;
}



$(document).ready(function () {
    DisabledInputs()
});

$(function () {
    $("#FEC_EMISION_DIS").css("width", "100%").kendoDatePicker();

    $("#FEC_NOTIFICACION_DIS").css("width", "100%").kendoDatePicker();


    $("#XID_TIPO_DOC_TRAMITE").css("width", "100%").kendoComboBox({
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

});


function DisabledInputs() {
    $("#XID_TIPO_DOC_TRAMITE").attr('disabled', 'disabled');
    $("#NUM_DOC_TRAMITE").attr('disabled', 'disabled');
    $("#XID_ANO_TRAMITE").attr('disabled', 'disabled');
    $("#SEGMEN_DOC_TRAMITE").attr('disabled', 'disabled');
    $("#FEC_EMISION_DIS").attr('disabled', 'disabled');
}

function EnabledInputs() {
    $("#XID_TIPO_DOC_TRAMITE").removeAttr('disabled');
    $("#NUM_DOC_TRAMITE").removeAttr('disabled');
    $("#XID_ANO_TRAMITE").removeAttr('disabled');
    $("#SEGMEN_DOC_TRAMITE").removeAttr('disabled');
    $("#FEC_EMISION_DIS").removeAttr('disabled');
}

$("#bntSaveSometimiento").bind("click", function () {
    if (validDatosSometimiento()) {

        var T_GEND_DISPOSICION_INFRACCION = {

            XID_DISPOSICION_INFRACCION: $("#XID_DISPOSICION_INFRACCION").val(),
            XID_DETALLE_INFRACCION: $("#XID_DETALLE_INFRACCION_DIS").val(),
            XID_TIPO_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").val(),
            NUM_DOC_TRAMITE: $("#NUM_DOC_TRAMITE").val(),
            XANO: $("#XID_ANO_TRAMITE").val(),
            SEGMEN_DOC_TRAMITE: $("#SEGMEN_DOC_TRAMITE").val(),
            FEC_EMISION_DIS: $("#FEC_EMISION_DIS").val(),
            FEC_NOTIFICACION_DIS: $("#FEC_NOTIFICACION_DIS").val(),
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
            url: '/BandejaInfraccion/SaveSometimiento',
            type: 'POST',
            data: JSON.stringify({ objDisposicion: T_GEND_DISPOSICION_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDisposicionSome", "ulListaDisposicionSome", data.errores);
                } else {
                    $("#contenedor2").modal('hide');
                    cargarGridRuta();
                    bootbox.alert("Se actualizo con exito");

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


function validDatosSometimiento() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_TRAMITE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_TRAMITE": [{ ErrorMessage: "Debe seleccionar el Tipo de documento" }] })
    }

    if ($("#NUM_DOC_TRAMITE").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC_TRAMITE": [{ ErrorMessage: "Debe Ingresar un numero de Documento" }] })
    }

    if (parseInt($("#NUM_DOC_TRAMITE").val()) == 0) {
        flg = false;
        objData.push({ "NUM_DOC_TRAMITE": [{ ErrorMessage: "El numero de documento no debe ser 0" }] })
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

    if ($("#FEC_NOTIFICACION_DIS").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_NOTIFICACION_DIS_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_NOTIFICACION_DIS": [{ ErrorMessage: "Debe Ingresar la Fecha de Notifcacion" }] })
    }

    if (flg) {
        $("#divErrorDisposicionSome").hide();
    }
    else {
        $("#divErrorDisposicionSome").html('<strong>No se puede grabar</strong><ul id="ulListaDisposicionSome"></ul>');
        errorAddJS("divErrorDisposicionSome", "ulListaDisposicionSome", objData)
    }

    return flg;
}

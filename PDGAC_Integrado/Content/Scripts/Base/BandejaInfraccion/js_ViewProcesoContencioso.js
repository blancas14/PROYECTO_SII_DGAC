$(document).ready(function () {

});

$(function () {


    $("#FEC_CONTENCIOSO").css("width", "100%").kendoDatePicker();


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


    $("#XID_TIPO_RESULTADO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_RESULTADO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });


});


$("#bntSaveProcesoContencioso").bind("click", function () {
    if (validDatosProcesoContencioso()) {

        var T_GEND_DISPOSICION_INFRACCION = {

            XID_DISPOSICION_INFRACCION: $("#XID_DISPOSICION_INFRACCION").val(),
            XID_DETALLE_INFRACCION: $("#XID_DETALLE_INFRACCION_DIS").val(),
            XID_TIPO_DOC_REC: $("#XID_TIPO_DOC_REC").val(),
            NUM_DOC_REC: $("#NUM_DOC_REC").val(),
            XID_ANO_REC: $("#XID_ANO_REC").val(),

            DESC_EXPEDIENTE: $("#DESC_EXPEDIENTE").val(),
            XID_TIPO_RESULTADO: $("#XID_TIPO_RESULTADO").val(),
            OBS_RESULTADO: $("#OBS_RESULTADO").val(),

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
            url: '/BandejaInfraccion/SaveProcesoContencioso',
            type: 'POST',
            data: JSON.stringify({ objDisposicion: T_GEND_DISPOSICION_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDisposicionProcesoContencioso", "ulListaDisposicionProcesoContencioso", data.errores);
                } else {
                    $("#contenedor2").modal('hide');
                    cargarGridRuta();
                    bootbox.alert("Se Guardo con exito la disposicion");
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


function validDatosProcesoContencioso() {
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

    /*
    if ($("#DESC_EXPEDIENTE").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_EXPEDIENTE": [{ ErrorMessage: "Debe ingresar la descripcion del Expediente" }] })
    }

    if ($("#XID_TIPO_RESULTADO").data("kendoComboBox").value() == null || $("#XID_TIPO_RESULTADO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_RESULTADO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_RESULTADO": [{ ErrorMessage: "Debe seleccionar el Resultado" }] })
    }
    */

    if (flg) {
        $("#divErrorDisposicionProcesoContencioso").hide();
    }
    else {
        $("#divErrorDisposicionProcesoContencioso").html('<strong>No se puede grabar</strong><ul id="ulListaDisposicionProcesoContencioso"></ul>');
        errorAddJS("divErrorDisposicionProcesoContencioso", "ulListaDisposicionProcesoContencioso", objData)
    }

    return flg;
}


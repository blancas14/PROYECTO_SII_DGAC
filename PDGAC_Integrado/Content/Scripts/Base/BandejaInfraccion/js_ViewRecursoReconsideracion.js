$(document).ready(function () {
    VerifciaFechas();
});

$(function () {


    $("#FEC_EMISION_DIS").css("width", "100%").kendoDatePicker();
    $("#FEC_EMISION_NOTI").css("width", "100%").kendoDatePicker();
    $("#FEC_NOTIFICACION_DIS").css("width", "100%").kendoDatePicker();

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

    /*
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

$("#bntSaveRecursoReconsideracion").bind("click", function () {
    if (validDatosRecursoReconsideracion()) {

        var T_GEND_DISPOSICION_INFRACCION = {

            XID_DISPOSICION_INFRACCION: $("#XID_DISPOSICION_INFRACCION").val(),
            XID_DETALLE_INFRACCION: $("#XID_DETALLE_INFRACCION_DIS").val(),

            XID_TIPO_DOC_REC: $("#XID_TIPO_DOC_REC").val(),
            NUM_DOC_REC: $("#NUM_DOC_REC").val(),
            XID_ANO_REC: $("#XID_ANO_REC").val(),

            //XID_TIPO_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").val(),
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
            url: '/BandejaInfraccion/SaveRecursoReconsideracion',
            type: 'POST',
            data: JSON.stringify({ objDisposicion: T_GEND_DISPOSICION_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDisposicionRecursoReconsideracion", "ulListaDisposicionRecursoReconsideracion", data.errores);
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


function validDatosRecursoReconsideracion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    //----------
    if ($("#XID_TIPO_DOC_REC").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_REC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_REC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_REC": [{ ErrorMessage: "Debe seleccionar el Tipo de documento del Recurso" }] })
    }

    if ($("#NUM_DOC_REC").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC_REC": [{ ErrorMessage: "Debe Ingresar un numero de Documento de Recurso" }] })
    }

    if (parseInt($("#NUM_DOC_REC").val()) == 0) {
        flg = false;
        objData.push({ "NUM_DOC_REC": [{ ErrorMessage: "El numero de documento del recurso no debe ser 0" }] })
    }

    if ($("#XID_ANO_REC").data("kendoComboBox").value() == null || $("#XID_ANO_REC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_REC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO_REC": [{ ErrorMessage: "Debe seleccionar el año del Recurso" }] })
    }
    /*
    //-----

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

    //--------

    if ($("#XID_TIPO_DOC_NOTI").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_NOTI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_NOTI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_NOTI": [{ ErrorMessage: "Debe seleccionar el Tipo de documento de la Notificacion" }] })
    }

    if ($("#NUM_DOC_NOTI").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC_NOTI": [{ ErrorMessage: "Debe Ingresar un numero de Documento de la Notificacion" }] })
    }

    if (parseInt($("#NUM_DOC_NOTI").val()) == 0) {
        flg = false;
        objData.push({ "NUM_DOC_NOTI": [{ ErrorMessage: "El numero de documento de la Notificacion no debe ser 0" }] })
    }

    if ($("#XID_ANO_NOTI").data("kendoComboBox").value() == null || $("#XID_ANO_NOTI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_NOTI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO_NOTI": [{ ErrorMessage: "Debe seleccionar el año del Documento de Notificacion" }] })
    }

    if ($("#SEGMENT_DOC_NOTI").val().trim() == "") {
        flg = false;
        objData.push({ "SEGMENT_DOC_NOTI": [{ ErrorMessage: "Debe ingresar el segmento final del documento de Notificacion" }] })
    }

    if ($("#FEC_EMISION_NOTI").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_EMISION_NOTI_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_EMISION_NOTI": [{ ErrorMessage: "Debe Ingresar la Fecha de Emision de la Notificacion" }] })
    }

    if ($("#FEC_NOTIFICACION_DIS").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_NOTIFICACION_DIS_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_NOTIFICACION_DIS": [{ ErrorMessage: "Debe Ingresar la Fecha de Notifcacion" }] })
    }

    //-----

    if ($("#XID_TIPO_RESULTADO").data("kendoComboBox").value() == null || $("#XID_TIPO_RESULTADO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_RESULTADO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_RESULTADO": [{ ErrorMessage: "Debe seleccionar el resultado del recurso" }] })
    }
    */

    if (flg) {
        $("#divErrorDisposicionRecursoReconsideracion").hide();
    }
    else {
        $("#divErrorDisposicionRecursoReconsideracion").html('<strong>No se puede grabar</strong><ul id="ulListaDisposicionRecursoReconsideracion"></ul>');
        errorAddJS("divErrorDisposicionRecursoReconsideracion", "ulListaDisposicionRecursoReconsideracion", objData)
    }

    return flg;
}


function VerifciaFechas()
{
    var str_fec_emision_dis = $("#FEC_EMISION_DIS").val();
    var str_fec_emision_noti = $("#FEC_EMISION_NOTI").val();
    var str_fec_notificacion = $("#FEC_NOTIFICACION_DIS").val();

    if(str_fec_emision_dis.substring(6,10)=='0001')
    {
        $("#FEC_EMISION_DIS").val('');
    }
    if (str_fec_emision_noti.substring(6, 10) == '0001') {
        $("#FEC_EMISION_NOTI").val('');
    }
    if (str_fec_notificacion.substring(6, 10) == '0001') {
        $("#FEC_NOTIFICACION_DIS").val('');
    }
}





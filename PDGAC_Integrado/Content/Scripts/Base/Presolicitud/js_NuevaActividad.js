$(document).ready(function () {
    $(".KendoCombo").css("width", "100px").kendoComboBox({});
    $(".kendoDate").css("width", "100%").kendoDatePicker();


});

function ValidaSearchExpediente() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#NUM_EXPEDIENTE").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_EXPEDIENTE": [{ ErrorMessage: "Debe Ingrasar el numero del documento" }] })
    }

    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if (flg) {
        $("#divErrorNuevaActividad").hide();
    }
    else {
        $("#divErrorNuevaActividad").html('<strong>No se puede grabar</strong><ul id="ulListaErrorNuevaActividad"></ul>');
        errorAddJS("divErrorNuevaActividad", "ulListaErrorNuevaActividad", objData)
    }

    return flg;
}

$("#btn_SearchExpediente").bind("click", function () {
    if (ValidaSearchExpediente()) {
        $("#divErrorNuevaActividad").hide();
        $(".valError").removeClass("valError");
        var _num_exp = $("#NUM_EXPEDIENTE").val();
        var _anio_exp = $("#XID_ANO").val();

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PreSolicitud/BuscarExpediente',
            type: 'POST',
            data: JSON.stringify({ num_expediente: _num_exp, xid_anio: _anio_exp }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (JsonResponse) {
                if (!JsonResponse.rpta) {
                    errorAddModelo("divErrorNuevaActividad", "ulListaErrorNuevaActividad", JsonResponse.lista);
                } else {
                    var data = JsonResponse.o_GENM_CERTIF_REUNIONES;

                    $("#DOC_STD").val(data.DOC_STD);
                    $("#DOC_NUM_ORIGEN_STD").val(data.DOC_NUM_ORIGEN_STD);
                    $("#DOC_SOLICITANTE_STD").val(data.DOC_SOLICITANTE_STD);
                    $("#FEC_INGRESO").val(data.FEC_INGRESO);
                    $("#ASUNTO_DOC_STD").val(data.ASUNTO_DOC_STD);

                    $("#NUM_EXPEDIENTE").attr('disabled', 'disabled');
                    $("#XID_ANO").data("kendoComboBox").enable(false);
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

$("#btn_Refresh").bind("click", function () {
    LimpiarCampos();
});

function LimpiarCampos() {
    $("#NUM_EXPEDIENTE").removeAttr('disabled');
    $("#NUM_EXPEDIENTE").val('');
    $("#NUM_EXPEDIENTE").focus();
    $("#XID_ANO").data("kendoComboBox").enable(true);

    $("#DOC_STD").val('');
    $("#DOC_NUM_ORIGEN_STD").val('');
    $("#DOC_SOLICITANTE_STD").val('');
    $("#FEC_INGRESO").val('');
    $("#ASUNTO_DOC_STD").val('');
}

$("#btnRegistrarActividad").bind("click", function () {
    if (ValidaSaveExpediente()) {
        var T_GENM_CERTIF_REUNIONES = {
            ID_CERTIF_REUNINES:0,
            NUM_EXPEDIENTE:$("#NUM_EXPEDIENTE").val().trim(),
            XID_ANO:$("#XID_ANO").data("kendoComboBox").value(),
            DOC_STD: $("#DOC_STD").val().trim(),
            DOC_NUM_ORIGEN_STD: $("#DOC_NUM_ORIGEN_STD").val().trim(),
            DOC_SOLICITANTE_STD: $("#DOC_SOLICITANTE_STD").val().trim(),
            FEC_INGRESO: $("#FEC_INGRESO").val().trim(),
            ASUNTO_DOC_STD: $("#ASUNTO_DOC_STD").val().trim(),
            OBS_REUNION: $("#OBS_REUNION").val().trim(),
            XID_CERTIF_REUNINES: $("#XID_CERTIF_REUNINES").val().trim(),
            XID_PROCESO_CERTIFICACION: $("#XID_PROCESO_CERTIFICACION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
        }

        console.log(T_GENM_CERTIF_REUNIONES);
        
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PreSolicitud/SaveActividad',
            type: 'POST',
            data: JSON.stringify({ objActividad: T_GENM_CERTIF_REUNIONES }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorNuevaActividad", "ulListaErrorNuevaActividad", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    CargaListadoReuniones();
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


function ValidaSaveExpediente() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#NUM_EXPEDIENTE").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_EXPEDIENTE": [{ ErrorMessage: "Debe Ingrasar el numero del documento" }] })
    }

    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#DOC_NUM_ORIGEN_STD").val().trim() == "") {
        flg = false;
        objData.push({ "DOC_NUM_ORIGEN_STD": [{ ErrorMessage: "No se Localizo ningun documento" }] })
    }

    if (flg) {
        $("#divErrorNuevaActividad").hide();
    }
    else {
        $("#divErrorNuevaActividad").html('<strong>No se puede grabar</strong><ul id="ulListaErrorNuevaActividad"></ul>');
        errorAddJS("divErrorNuevaActividad", "ulListaErrorNuevaActividad", objData)
    }

    return flg;
}
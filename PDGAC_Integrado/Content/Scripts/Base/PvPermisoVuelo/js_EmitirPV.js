$(document).ready(function () {
    var maxLength = 350;
    $('#txa_Cuerpo').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars_Cuerpo').text(length + ' caracteres restantes');
    });

    var maxLength2 = 200;
    $('#OBSERVACION_EMISION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength2 - length;
        $('#chars_Observacion').text(length + ' caracteres restantes');
    });
});

$("#btnEmitirPV").bind("click", function () {
    if (ValidCorreoPara()) {
        EmitePV();
    }
});

function EmitePV() {
    var formData = new FormData();
    var comentariosAdicionales = $("#txa_Cuerpo").val()
    formData.append("COMENTARIOS_ADICIONALES_CORREO", comentariosAdicionales);
    formData.append("XID_PV_SOLICITUD_PERMISO", $("#XID_PV_SOLICITUD_PERMISO").val());
    formData.append("XCONT_SOLICITUD_PERMISO", $("#XCONT_SOLICITUD_PERMISO").val());
    formData.append("FECHA_PERMISO_INICIO", $("#FECHA_PERMISO_INICIO").val());
    formData.append("FECHA_PERMISO_FIN", $("#FECHA_PERMISO_FIN").val());
    formData.append("TIPO_CODIGO", $("#TIPO_CODIGO").val());
    formData.append("FLG_ACTUALIZACION", $("#FLG_ACTUALIZACION").val());
    formData.append("CORRELATIVO", $("#CORRELATIVO").val());
    formData.append("OBSERVACION_EMISION", $("#OBSERVACION_EMISION").val());

    var l_Para_Correo = [];
    $('#tbl_Para tr').each(function () {
        var Para_correo = $(this).closest('tr').find("span.correo").html();
        l_Para_Correo.push(Para_correo);
    });
    formData.append("CORREO_PARA", l_Para_Correo);

    var l_CC_Correo = [];
    $('#tbl_CC tr').each(function () {
        var CC_correo = $(this).closest('tr').find("span.correo").html();
        l_CC_Correo.push(CC_correo);
    });
    formData.append("CORREO_CC", l_CC_Correo);

    $.ajax({
        type: 'POST',
        url: '/PvPermisoVuelo/SaveEmitePV',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {
            $("#btnEmitirPV").prop("disabled", true);
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorEmision", "ulListaErrorEmision", data.errores);
            } else {
                $(".contenedor").modal("hide");
                bootbox.confirm({
                    message: data.message,
                    buttons: {
                        confirm: {
                            label: '<i class="fa fa-print"></i>&nbsp; Imprimir',
                            className: 'btn-primary'
                        },
                        cancel: {
                            label: 'Cerrar',
                            className: 'btn-default'
                        }
                    },
                    callback: function (result) {
                        if (!result) {
                            location.reload();
                        }
                        else {
                            console.log(data.XID_PV_SOLICITUD_PERMISO, data.XID_PV_EMISION_PERMIS_VUELO, data.XCONT_PERMISO_PVI);
                            PrintContanciaPDF(data.XID_PV_SOLICITUD_PERMISO, data.XID_PV_EMISION_PERMIS_VUELO, data.XCONT_PERMISO_PVI);
                        }
                    }
                });
            }
            $("#btnEmitirPV").prop("disabled", false);
            desbloqObject();
        }
    });
}

function PrintContanciaPDF(XID_PV_SOLICITUD_PERMISO, XID_PV_EMISION_PERMIS_VUELO, XCONT_PERMISO_PVI) {
    var url = '/PvPermisoVuelo/DownloadEmisionPV?XID_PV_SOLICITUD_PERMISO=' + XID_PV_SOLICITUD_PERMISO + '&XID_PV_EMISION_PERMIS_VUELO=' + XID_PV_EMISION_PERMIS_VUELO + '&XCONT_PERMISO_PVI=' + XCONT_PERMISO_PVI;
    var divModal = $(this).attr('data-div');
    var divContenedor = $(this).attr('data-contenedor');

    var seccionModal = ".seccionModal";
    var seccionContenedor = ".contenedor";

    if (divModal)
        seccionModal = "#" + divModal;

    if (divContenedor)
        seccionContenedor = "#" + divContenedor;

    $.ajax({
        url: url,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            desbloqObject();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });
}

function ValidCorreoPara() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($('#tbl_Para tr').length == 0) {
        flg = false;
        objData.push({ "tbl_Para": [{ ErrorMessage: "De ingresar como mínimo un correo" }] })
    }
    if (flg) {
        $("#divErrorEmision").hide();
    }
    else {
        $("#divErrorEmision").html('<strong>No se puede Continuar</strong><ul id="ulListaErrorEmision"></ul>');
        errorAddJS("divErrorEmision", "ulListaErrorEmision", objData)
    }
    return flg;
}

$('body').on("click", ".btnRemoveEmail", function () {
    $(this).closest('tr').remove();
});
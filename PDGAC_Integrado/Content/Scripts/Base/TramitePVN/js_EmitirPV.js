$(document).ready(function () {

    $("#NUMERACION").focus();

    $("#XID_ANO").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    
});

$("#btnEmitirPV").bind("click", function () {
    if (validDatosEmitirPV()) {
        EmitePV();
    }
    
});

function EmitePV() {
    var formData = new FormData();

    var totalFiles = document.getElementById("fileEmision").files.length;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("fileEmision").files[i];
        formData.append("Documento_Adjunto", file);
    }

    formData.append("XID_PERMISO_VUELO", $("#XID_PERMISO_VUELO").val());
    formData.append("NUMERACION", $("#NUMERACION").val());
    formData.append("XCONT_PERMISO", $("#XCONT_PERMISO").val());
    formData.append("XID_ANO", $("#XID_ANO").data("kendoComboBox").value());
    formData.append("OBS_EMISION", $("#OBS_EMISION").val());

    $.ajax({
        type: 'POST',
        url: '/TramitePVN/SaveEmitePV',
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
                                label: '<i class="fa fa-print"></i>&nbsp; Imprmir',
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
                                PrintContanciaPDF(data.XCONT_PERMISO, data.XID_PERMISO_VUELO, data.XID_EMISION_PV);
                            }
                        
                        }
                    });
                
                }
                $("#btnEmitirPV").prop("disabled", false);
                desbloqObject();
        }
    });
}

function validDatosEmitirPV() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#NUMERACION").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERACION": [{ ErrorMessage: "Debe ingresar una numeración" }] })
    }
    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar un año" }] })
    }
    if ($("#fileEmision")[0].files.length == 0)
    {
        flg = false;
        objData.push({ "fileEmision": [{ ErrorMessage: "Debe adjuntar la transmision AMHS" }] })
    }

    if (flg) {
        $("#divErrorEmision").hide();
    }
    else {
        $("#divErrorEmision").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEmision"></ul>');
        errorAddJS("divErrorEmision", "ulListaErrorEmision", objData)
    }

    return flg;
}

function PrintContanciaPDF(cont_permiso, xid_permiso_vuelo, xid_emision_pv) {

    var url = '/TramitePVN/DownloadEmisionPV?XCONT_PERMISO=' + cont_permiso + '&XID_PERMISO_VUELO=' + xid_permiso_vuelo + '&XID_EMISION_PV=' + xid_emision_pv;
    var divModal = $(this).attr('data-div');
    var divContenedor = $(this).attr('data-contenedor');

    var seccionModal = ".seccionModal";
    var seccionContenedor = ".contenedor";

    if (divModal) {
        seccionModal = "#" + divModal;
    }

    if (divContenedor) {
        seccionContenedor = "#" + divContenedor;
    }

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
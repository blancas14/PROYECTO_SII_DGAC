$(document).ready(function () {
    
    $('[data-toggle="tooltip"]').tooltip();

    var flg_vencimiento = $("#XFLG_VENCIMIENTO").val();
    var fech_vencimiento = $("#XFECHA_VENCIMIENTO").val();
    var xdiscrepancia = $("#XID_DISCREPANCIA_MEDICO").val().trim().length;
    
    

    var tipo_sustento_ds = $("#txtIdTipoSustento").val();
    var tipo_criticidad_ds = $("#txtIdTipoCriticidad").val();

    

    $("#FECHA_VENCIMIENTO").kendoDatePicker({
        change: function (e) {

            if ($("#FECHA_VENCIMIENTO").val() == "") {
                $("#divFlgFechaVenc").hide();
                $("#FLG_FECHA_VENCIMIENTO").prop("checked", false);

            } else {
                $("#divFlgFechaVenc").show();
            }

        }
    });

    $("#XTIPO_SUSTENTO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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

    if ($("#FECHA_VENCIMIENTO").val() == '01/01/0001') {
        $("#FECHA_VENCIMIENTO").val("");
    }

    $("#XDISCREP_CRI_COORDI_DS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

            }
        }
    });

   // $('[data-toggle="tooltip"]').tooltip();

    $("#btnRegistroDiscrepancia").bind("click", function () {
        if (validaDiscrepancia()) {
            saveDiscrepancia(true);
        }
    });

    $("#btnCancelarModalDiscrepancia").bind("click", function () {
        $("#ContenedormodalDiscrepancia").modal('hide');
    });

    $("#btnAgregarFileD").bind("click", function () {
        if (validaDiscrepancia()) {
            saveDiscrepancia(false);
        }
        
    });

    $("#btnDescargarFileD").bind("click", function (e) {
        e.preventDefault();
        var gridData = $("#gridFilesDiscrepancia").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {

            var strRuta = "/InspeccionMedico/DownloadDocumento?"
            strRuta += "Id_file=" + itemData.XID_ARCHIVO_DIS_MEDICO;

            window.open(strRuta);

        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });


    $("#btnEliminarFileD").bind("click", function () {
        var url = "/InspeccionMedico/DeleteArchivo";
        var gridData = $("#gridFilesDiscrepancia").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            $.ajax({
                type: "POST",
                datatype: 'json',
                url: url,
                data: JSON.stringify({ fileName: itemData.XID_ARCHIVO_DIS_MEDICO }),
                contentType: "application/json",
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqModal();
                    if (!data.rpta) {
                        errorAddModelo("divErrorDiscrepa", "ulListaDiscrepa", data.errores);
                        desbloqObject();
                    } else {
                        $('#gridFilesDiscrepancia').data('kendoGrid').dataSource.read();
                        $('#gridFilesDiscrepancia').data('kendoGrid').refresh();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });

    gridFileDiscrepancia();

    if ($("#XFLG_VALIDAR").val() == "1") {
        $("#btnRegistroDiscrepancia").hide();
        $("#FECHA_VENCIMIENTO").data("kendoDatePicker").enable(false);
        $("#XDISCREP_CRI_COORDI_DS").data("kendoComboBox").enable(false);
        $("#DOCUMENTO_SUSTENTO").removeAttr("readonly").attr("readonly", "readonly");
        $("#OBSERVACION_DISC").removeAttr("readonly").attr("readonly", "readonly");
        $("#XTIPO_SUSTENTO").data("kendoComboBox").enable(false);
        $("#btnAgregarFileD").hide();
        $("#btnEliminarFileD").hide();
    }

    if (xdiscrepancia > 0) {

        if (flg_vencimiento == "true") {
            $("#FLG_FECHA_VENCIMIENTO").prop("checked", true);
            $("#divFlgFechaVenc").show();
        }

    }
    else {

        if (flg_vencimiento == "true") {
            $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(fech_vencimiento);
            $("#FLG_FECHA_VENCIMIENTO").prop("checked", true);
            $("#divFlgFechaVenc").show();
        }

    }


});

function validaDiscrepancia() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    //var FechaVencimiento = isDate($("#FECHA_VENCIMIENTO").val());
    var fechainspeccion = $("#FECHA_INSPECCION").val();


    if ($("#XDISCREP_CRI_COORDI_DS").val().trim() == "") {
        flg = false;
        $('[aria-owns="XDISCREP_CRI_COORDI_DS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XDISCREP_CRI_COORDI_DS": [{ ErrorMessage: "Debe seleccionar una Cripticidad" }] })
    }

    if ($("#DOCUMENTO_SUSTENTO").val().trim() == "") {
        flg = false;
        objData.push({ "DOCUMENTO_SUSTENTO": [{ ErrorMessage: "Debe ingresar Documento Sustento" }] })
    }

    if ($("#OBSERVACION_DISC").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION_DISC": [{ ErrorMessage: "Debe ingresar un Detalle" }] })
    }
    if ($("#XTIPO_SUSTENTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="XTIPO_SUSTENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XTIPO_SUSTENTO": [{ ErrorMessage: "Debe seleccionar un tipo de sustento" }] })
    }
        
    if ($("#FECHA_VENCIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_VENCIMIENTO").parents("span").addClass("valError");
        objData.push({ "FECHA_VENCIMIENTO": [{ ErrorMessage: "Debe ingresar una Fecha Vencimiento Valida" }] })
    }
    else {

        if ($("#FECHA_INSPECCION").data("kendoDatePicker").value() > $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value()) {
            flg = false;
            $("#FECHA_VENCIMIENTO").parents("span").addClass("valError");
            objData.push({ "FECHA_VENCIMIENTO": [{ ErrorMessage: "La Fecha de Vencimiento no puede ser menor a la fecha de inspección (" + fechainspeccion + ") " }] })
        }

    }
    


    if (flg) {
        $("#divErrorDiscrepa").hide();
    }
    else {
        $("#divErrorDiscrepa").html('<strong>No se puede grabar</strong><ul id="ulListaDiscrepa"></ul>');
        errorAddJS("divErrorDiscrepa", "ulListaDiscrepa", objData)
    }

    return flg;
}

function saveDiscrepancia(flgCerrarModal) {
    var dataDiscrepancias = {
        XID_INSPECCION_MEDICO: $("#XID_INSPECCION_MEDICO").val(),
        XID_DISCREPANCIA_MEDICO: $("#XID_DISCREPANCIA_MEDICO").val(),        
        FECHA_VENCIMIENTO: $("#FECHA_VENCIMIENTO").data("kendoDatePicker").value(),
        XTIPO_SUSTENTO: $("#XTIPO_SUSTENTO option:selected").val(),
        DOCUMENTO_SUSTENTO: $("#DOCUMENTO_SUSTENTO").val(),
        XDISCREP_CRI_COORDI_DS: $("#XDISCREP_CRI_COORDI_DS option:selected").val(),
        OBSERVACION_DISC: $("#OBSERVACION_DISC").val(),
        ORDEN: $("#ORDEN").val()
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionMedico/SaveDiscrepancia',
        type: 'POST',
        data: JSON.stringify({ Discrepancia: dataDiscrepancias }),
        beforeSend: function () {
            bloquoteObject();
            bloquoteModal();
        },
        success: function (data) {
            desbloqModal();
            if (!data.rpta) {
                errorAddModelo("divErrorDiscrepa", "ulListaDiscrepa", data.errores);
                desbloqObject();
            } else {
                ConsultaDiscrepancia();
                LimpiarChecks();
                if (flgCerrarModal) {

                    if ($('#FLG_FECHA_VENCIMIENTO').is(':checked') == true) {
                        $("#XFLG_VENCIMIENTO").val("true");
                        $("#XFECHA_VENCIMIENTO").val($("#FECHA_VENCIMIENTO").val());
                    }
                    else {
                        $("#XFLG_VENCIMIENTO").val("");
                        $("#XFECHA_VENCIMIENTO").val("");
                    }
                    $("#contenedor2").modal('hide');
                }
                else {
                    $("#XID_DISCREPANCIA_MEDICO").val(data.discrepancia);
                    modalAjaxRequestGet3('/InspeccionMedico/FileDiscrepancia', '', '', '');
                }
                $("#btnGenerarOficio").show();
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}

function gridFileDiscrepancia() {
    $("#gridFilesDiscrepancia").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionMedico/ConsultaArchivos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Discrepancia: $('#XID_DISCREPANCIA_MEDICO').val() });
            }
        },
        schema: {
            data: "lista",
            type: 'json',
            model: {
                fields: {
                    XID_ARCHIVO_DIS_MEDICO: { type: "string" },
                    ARCHIVO: { type: "string" },
                    FLG_ESTADO: { type: "string" },
                    XID_DISCREPANCIA_MEDICO: { type: "string" },
                    DESCRIPCION: { type: "string" }
                }
            }
        }
    });

    var grid = $("#gridFilesDiscrepancia").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        selectable: "row",
        columns: [
            {
                field: "XID_ARCHIVO_DIS_MEDICO",
                width: 90,
                title: "XID_ARCHIVO_DIS_MEDICO",
                hidden: true
            }, {
                field: "ARCHIVO",
                width: 90,
                title: "ARCHIVO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                flex: 1,
                title: "DESCRIPCION"
            }]
    }).data("kendoGrid");
}

var maxLength = 3985;
$('#OBSERVACION_DISC').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#chars').text(length + ' caracteres restantes');
})
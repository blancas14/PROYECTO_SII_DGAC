var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            {
                width: 50,
                template: templateFunction,
            },
            {
                width: 50,
                template: templateSituacion,
            },
            { field: "XID_PV_SOLICITUD_PERMISO", hidden: true },
            { field: "XCONT_SOLICITUD_PERMISO", hidden: true },
            { field: "XID_PV_EMISION_PERMIS_VUELO", hidden: true },
            { field: "FLG_ARCHIVADO_OPERADOR", hidden: true },
            { field: "DESC_NUM_PERMISO", title: "N° PV", width: "130px" },
            { field: "NUM_ACTUALIZACION", title: "N° Act.", width: "70px" },
            { field: "STR_EXPEDIENTE_TUPA", title: "Expediente", width: "130px" },
            { field: "FULL_NAME_SOLICITANTE", title: "Solicitante", template: '<span class="fa fa-user"></span> #:FULL_NAME_SOLICITANTE#', width: "300px" },
            { field: "RAZON_SOCIAL_OPERADOR", title: "Operador", width: "300px" },
            { field: "STR_FEC_TRAMITE", title: "Fecha de Solicitud", width: "150px" },
            { field: "STR_FEC_EMISION", title: "Fecha de Emisión", width: "150px" },
            {
                title: "Acciones"
                , width: "170px"
                , template: 
                    '<a role="button" data-url="/PvPermisoVuelo/DetalleTramite?xid=#:XID_PV_SOLICITUD_PERMISO#" class="modalMTC btn btn-success btn-xs"><span title="Ver detalle del permiso" class="glyphicon glyphicon-eye-open"></span></a>&nbsp;' +
                    '<a role="button" data-url="/PvPermisoVuelo/DetalleTrazabilidad?xid=#:XID_PV_SOLICITUD_PERMISO#" class="modalMTC btn btn-success btn-xs"><span title="Ver trazabilidad del permiso" class="fa fa-history"></span></a>&nbsp;' +
                    '#if (DESC_NUM_PERMISO !== "N/A") {#' +
                    '<a href="/PvPermisoVuelo/Download_PV?XID_PV_EMISION_PERMIS_VUELO=#:XID_PV_EMISION_PERMIS_VUELO#" class="btn btn-primary btn-xs"><span title="Descargar Permiso de Vuelo" class="glyphicon glyphicon-download"></span></a>' +
                    '#}#' +
                    '#if (FLG_ARCHIVADO_OPERADOR == false) {#' +
                    '<a class="btnArchivarPV btn btn-primary btn-xs" data-xid="#:XID_PV_SOLICITUD_PERMISO#" data-xcont="#:XCONT_SOLICITUD_PERMISO#"><span title="Archivar" class="fa fa-archive"></span></a>'+
                    '#}#'
            }
        ]; 

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/PvPermisoVuelo/ListarPermisoVueloOperador",
                        type: "GET",
                        data: function () {
                            return {
                                NRO_PV: $('#NRO_PV').val(),
                                NRO_TRAMITE: $('#NRO_TRAMITE').val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL"
                },
                requestStart: function () {
                    if (!total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!total) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            columns: columnOptions,
            pageable: {
                pageSize: 10
            }
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;
        total = records.total();
        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();

function templateFunction(dataItem) {
    var cell = "";
    var item = "";
    item += "<label>"
    item += "<input type='radio' class='radio' name='RbtnRadio' onclick='setDataItem(this);' value='" + dataItem.XID_PERMISO_VUELO + "' />";
    item += "</label>"
    cell += item;
    return cell;
};

function templateSituacion(dataItem) {

    var cell = "";
    var item = "";
    var item = "<span class='badge' style='background-color:" + dataItem.COLOR + " '>&nbsp;&nbsp;</span>";
    cell += item;
    return cell;
};

function setDataItem(item) {
    UnselectedRow();

    var grid = $("#ajaxDiv>div").data("kendoGrid");
    var row = $(item).closest("tr");
    row.addClass("k-state-selected");
    var dataItem = grid.dataItem(row);
    $("#lblSituación").html(dataItem.DESC_SITUACION_ESP);
}

function UnselectedRow() {
    $('.radio').each(function (idx, item) {
        $(item).closest('tr').removeClass("k-state-selected");
    });
    $("#lblSituación").html('');
}

function _ClearInputs() {
    $("#NRO_PV").val('');
    $('#NRO_TRAMITE').val('');
}

$(function () {
    $("#FECHA_TRAMITE").kendoDatePicker({
        depth: "year",
        start: "year",
        format: "MMMM yyyy",
    });

    $("#TIPO_AUTORIZACION").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    ajaxGrid.Initialize();

    $("#BandejaOperador").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/PvPermisoVuelo/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnClear").click(function (e) {
        e.preventDefault();
        _ClearInputs();
        ajaxGrid.Refresh();
    });

    $("#btnTrazabilidadPV").on("click", function (e) {
        var radio = $("input[type='radio']:checked").val();
        var _url = $(this).attr('data-url');

        if (radio == null)
            return bootbox.alert("Seleccione un registro de la tabla");
        else {
            var grid = $("#ajaxDiv>div").data("kendoGrid");
            var row = $(".k-state-selected").closest("tr");
            var dataItem = grid.dataItem(row);
            var url = _url + '?XID_PERMISO_VUELO=' + dataItem.XID_PERMISO_VUELO + '&XCONT_PERMISO=' + dataItem.XCONT_PERMISO;
            $(location).attr("href", url);
        }
    });

    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();
        UnselectedRow();

        $.ajax({
            dataType: "json",
            url: "/PvPermisoVuelo/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });
});

$(function () {
    $(document).off("click", ".btnArchivarPV").on("click", ".btnArchivarPV", function () {
        var xid = $(this).data("xid");  
        var xcont = $(this).data("xcont"); 
        var url = '/PvPermisoVuelo/ArchivarOperador';
        bootbox.confirm("¿Esta seguro de archivar el permiso de vuelo?", function (result) {
            console.log(result);
            if (result) {
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: url,
                    type: 'POST',
                    data: JSON.stringify({ XID_PV_SOLICITUD_PERMISO: xid, XCONT_SOLICITUD_PERMISO: xcont }),
                    beforeSend: function () {
                        waitingDialog.show('Archivando');
                        setTimeout(function () { waitingDialog.hide(); }, 2000);
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorArchive", "ulListaErrorArchive", data.errores);
                        } else {
                            setInterval(function () {
                                $(location).attr("href", data.url);
                            }, 2000);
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
    });

    /*INICIO*/
    var waitingDialog = waitingDialog || (function ($) {
        'use strict';
        // Creating modal dialog's DOM
        var $dialog = $(
            '<div class="modal fade" data-backdrop="static" data-keyboard="false" tabindex="-1" role="dialog" aria-hidden="true" style="padding-top:15%; overflow-y:visible;">' +
            '<div class="modal-dialog modal-m">' +
            '<div class="modal-content">' +
            '<div class="modal-header"><h3 style="margin:0;"></h3></div>' +
            '<div class="modal-body">' +
            '<div class="progress progress-striped active" style="margin-bottom:0;"><div class="progress-bar" style="width: 100%"></div></div>' +
            '</div>' +
            '</div></div></div>');

        return {
            /**
             * Opens our dialog
             * @param message Custom message
             * @param options Custom options:
             * 				  options.dialogSize - bootstrap postfix for dialog size, e.g. "sm", "m";
             * 				  options.progressType - bootstrap postfix for progress bar type, e.g. "success", "warning".
             */
            show: function (message, options) {
                // Assigning defaults
                if (typeof options === 'undefined') {
                    options = {};
                }
                if (typeof message === 'undefined') {
                    message = 'Loading';
                }
                var settings = $.extend({
                    dialogSize: 'm',
                    progressType: '',
                    onHide: null // This callback runs after the dialog was hidden
                }, options);

                // Configuring dialog
                $dialog.find('.modal-dialog').attr('class', 'modal-dialog').addClass('modal-' + settings.dialogSize);
                $dialog.find('.progress-bar').attr('class', 'progress-bar');
                if (settings.progressType) {
                    $dialog.find('.progress-bar').addClass('progress-bar-' + settings.progressType);
                }
                $dialog.find('h3').text(message);
                // Adding callbacks
                if (typeof settings.onHide === 'function') {
                    $dialog.off('hidden.bs.modal').on('hidden.bs.modal', function (e) {
                        settings.onHide.call($dialog);
                    });
                }
                // Opening dialog
                $dialog.modal();
            },
            /**
             * Closes dialog
             */
            hide: function () {
                $dialog.modal('hide');
            }
        };
    })(jQuery);
    /*FIN*/

    ajaxGrid.Initialize();
});
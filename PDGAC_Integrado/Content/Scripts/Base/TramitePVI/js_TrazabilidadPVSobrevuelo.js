var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#divAcciones").html("<div></div>");
        var grid = $("div", container);
        var columnOptions = [
            { field: "XID_PV_PASO_SOLICITUD_PERM", hidden: true },
            { field: "XCONT_SOLICITUD_PERMISO", hidden: true },
            { field: "STR_FEC_REG", hidden: true },
            { field: "FLG_DERIVADO_DGAC", hidden: true },
            { field: "X_PASO", title: "N° Paso", width: "70px" },
            {
                width: 50,
                template: templateSituacion
            },
            { field: "DESC_PASO", title: "Situación", width: "170px" },
            { field: "LOGIN", title: "Usuario", width: "120px" },
            {
                field: "FEC_REG", title: "Fecha de <br>Registro", width: "170px", type: "date",
                format: "{0:dd-MM-yyyy HH:mm tt}"
            },
            { field: "OBSERVACIONES", title: "Observación", width: "300px" },
            //{
            //    title: "Acciones",
            //    width: "90px",
            //    template: `
            //                <div align="center">
            //                    # if (X_PASO == 1) {#
            //                        <a title="Ver detalle de la derivación" 
            //                            onclick="window.open('/TramitePVI/DownloadDocumento?XID_FILE_PERMISO_AUT=${$("#DESC_FILE").val()}')"
            //                            class="btn btn-primary btn-xs modalMTC">
            //                            <span class="fa fa-search"></span>Ver detalle
            //                        </a>
            //                    # } else if (FLG_APROBADO == true) {#  
            //                        <a title="Imprimir Solicitud" 
            //                            data-url="/TramitePVI/EmitirPVO?XID_SOL_PERMIS_INTERNACI_PV=#:XID_SOL_PERMIS_INTERNACI_PV#&XCONT_SOL_PERMIS_INTERNACI=#:XCONT_SOL_PERMIS_INTERNACI#"
            //                            class="btn btn-xs btn-secundary modalMTC">
            //                            <span class="fa fa-print"></span>&nbsp;Solicitud
            //                        </a>
            //                    # } #
            //                </div>
            //            `
            //}
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/TramitePVI/ListarAccionesPVSobrevuelo",
                        type: "GET",
                        data: function () {
                            return {
                                XID_PV_SOLICITUD_PERMISO: $("#XID_PV_SOLICITUD_PERMISO").val(),
                                XCONT_SOL_PERMIS_INTERNACI: $("#XCONT_SOLICITUD_PERMISO").val()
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

function templateSituacion(dataItem) {
    var cell = "";
    var item = "";
    var item = "<span class='badge' style='background-color:" + dataItem.COLOR_PASO + " '>&nbsp;&nbsp;</span>";
    cell += item;
    return cell;
};

$(function () {
    $("#btnArchivarPV").click(function () {

        var url = $(this).attr('data-url');
        bootbox.confirm("¿Esta seguro de archivar el permiso de vuelo?", function (result) {
            if (result) {
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: url,
                    type: 'POST',
                    data: JSON.stringify({ XID_PV_SOLICITUD_PERMISO: $("#XID_PV_SOLICITUD_PERMISO").val() }),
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

    $("#btnReturn").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", "IndexSobrevuelo");
    });
});


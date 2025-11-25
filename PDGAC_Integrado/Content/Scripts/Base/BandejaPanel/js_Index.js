




var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_RECLAMO_SERVICIO", hidden: true },
            { field: "NOMBRE_NOTIFICADOR", title: "NOMBRE DEL NOTIFICADOR", width: "220px" },
            { field: "TITULO_ESPANOL", title: "SERVICIO", width: "250px" },
            { field: "DESC_TIPO_REGISTRO", title: "TIPO REGISTRO", width: "130px" },
            { field: "FEC_RECLAMO", type: "date", title: "FECHA REGISTRO", width: "150px", format: "{0:dd-MM-yyyy HH:mm }" }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/BandejaPanel/ListarMensajeServicios",
                        type: "GET",
                        data: function () {
                            return {
                                XID_TIPO_REGISTRO_SERVICIO: $("#L_TipoRegistro").data("kendoComboBox").value(),
                                XID_PANEL_SERVICIO: $("#L_Servicio").data("kendoComboBox").value(),
                                NOMBRE_NOTIFICADOR: $('#txt_Notificador').val()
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
            selectable: 'simple',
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

$(function () {

    $("#txt_Notificador").focus();

    $("#L_Servicio").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            e.preventDefault();

            $.ajax({
                dataType: "json",
                url: "/TramiteOnline/TestConnection",
                success: function (data) {
                    ajaxGrid.Refresh();
                }
            });
        }
    });

    $("#L_TipoRegistro").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            e.preventDefault();

            $.ajax({
                dataType: "json",
                url: "/TramiteOnline/TestConnection",
                success: function (data) {
                    ajaxGrid.Refresh();
                }
            });
        }
    });


    ajaxGrid.Initialize();

    $("#BusquedaMensajesPanel").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnVerDetalle").on("click", function (e) {
        e.preventDefault();

        var url = $(this).attr('data-url');
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");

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
            data: { XID_RECLAMO_SERVICIO: selectedItem.XID_RECLAMO_SERVICIO },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

        /*
        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");
        bootbox.confirm("¿Estas seguro de Finalizar la Atención del Personal Aeronáutico?", function (result) {
            if (result) {

                var url = '/LicenciaHabilitacion/AtenderEmisionLic';

                var T_GEND_EMISION_CARD = {
                    ID_EMISION_CARD: 0,
                    ID_LICENCIA: 0,
                    ID_USUARIO_REG: null,
                    FEC_REG: null,
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null,
                    XID_LICENCIA: selectedItem.XID_LICENCIA,
                    ID_PAGO_ONLINE: selectedItem.ID_PAGO_ONLINE
                }

                console.log(url);
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: url,
                    type: 'POST',
                    data: JSON.stringify({ objEmisionCard: T_GEND_EMISION_CARD }),
                    beforeSend: function () {
                        bloquoteObject();
                        $("#btnEmisionCard").toggleDisable();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            ajaxGrid.Refresh();
                        }
                        $("#btnEmisionCard").toggleEnable();
                        desbloqObject();
                    }
                });


            }
        });

        */
    });

    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        LimpiaValores();

        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });
});


function LimpiaValores() {
    $("#txt_Notificador").val('');
    $("#txt_Notificador").focus();
    $("#L_Servicio").data("kendoComboBox").value('');
    $("#L_TipoRegistro").data("kendoComboBox").value('');
}
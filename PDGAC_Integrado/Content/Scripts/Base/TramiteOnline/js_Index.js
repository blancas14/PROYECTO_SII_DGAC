var checkedIds = {};
var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            {
                title: "<input title='SELECCIONAR TODO' id='header-chb', type='checkbox', class='check-box' />",
                width: 30,
                template: "# if(FLG_ESTADO == true) {# <input type='checkbox' id='chbTodos1' class='checkbox' onclick='selectRow(this)' /> #} else {# <div>&nbsp;</div> #} #",
                field: "ID_PAGO_ONLINE"
            },
            { field: "ID_PAGO_ONLINE", hidden: true },
            { field: "XID_LICENCIA", hidden: true },
            { field: "ID_EMISION_CARD", hidden: true },
            { field: "ARCHIVO_FOTO", title: "FOTO", width: "100px", template: '<img src="/Upload/foto_percard?img=#:ARCHIVO_FOTO#" width="100%"/>' },
            { field: "PERSONAL_AERONAUTICO", title: "PERSONAL AERONAUTICO", template: '<p>#:PERSONAL_AERONAUTICO#</p> #:TIPO_DOCUMENTO#: #:NUMERO_DOCUMENTO#' },
            { field: "TIPO_DOCUMENTO", title: "TIPO DOCUMENTO", hidden: true },
            { field: "NUMERO_DOCUMENTO", title: "Nº DOCUMENTO", hidden: true },
            { field: "NRO_LICENCIA", width: "110px", title: "Nº LICENCIA" },
            { field: "TIPO_LICENCIA", width: "180px", title: "TIPO LICENCIA" },
            { field: "TIPO_TRAMITE", width: "180px", title: "TIPO TRAMITE" },
            { field: "DESCRIPCION_PAGO", hidden: true },
            { field: "FEC_PAGO", title: "FECHA TRAMITE", width: "180px", template: '#:FEC_PAGO# #:HORA_PAGO#' },
            { field: "HORA_PAGO", hidden: true }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/TramiteOnline/ListarConceptoPagoOnline",
                        type: "GET",
                        data: function () {
                            return {
                                PERSONAL_AERONAUTICO: $('#PERSONAL_AERONAUTICO').val(),
                                NUMERO_DOCUMENTO: $('#NUMERO_DOCUMENTO').val()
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
                    checkedIds = {};
                },
                serverPaging: true
            },
            columns: columnOptions,
            //selectable: 'simple',
            pageable: {
                pageSize: 20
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

        checkedIds = {};
        $(':checkbox').prop('checked', false).removeAttr('checked');
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();


$(function () {
    ajaxGrid.Initialize();
    //ajaxGrid.table.on("click", ".checkbox", selectRow);

    $("#BusquedaConceptoPagoOnline").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnEmisionCard").on("click", function (e) {
        e.preventDefault();

        var ListBandeja = [];

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#ajaxDiv");
        var selectedItem = grid.dataItem(selectedRows[0]);
        var str_lxid_pago_Online = '';

        var url = '/LicenciaHabilitacion/AtenderEmisionLic';

        if (selectedItem != undefined) {
            bootbox.confirm("¿Estas seguro de atender al personal seleccionado ?", function (result) {
                if (result) {

                    console.log(checkedIds);

                    $.each(checkedIds, function (index, item) {

                        var T_GENM_PAGO_ONLINE = {
                            ID_PAGO_ONLINE: item.ID_PAGO_ONLINE,
                            XID_LICENCIA: item.XID_LICENCIA
                        }
                        ListBandeja.push(T_GENM_PAGO_ONLINE);
                    });

                    console.log(ListBandeja);

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        data: JSON.stringify({ ListBandeja: ListBandeja }),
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
        }
        else {
            bootbox.alert('Seleccione por lo menos un registro');
        }

        /*
        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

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

        
        

        /*var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");

        modalAjaxReporte("/LicenciaHabilitacion/VerRptLicenciaCard", { XID_LICENCIA: selectedItem.XID_LICENCIA, ID_PAGO_ONLINE: selectedItem.ID_PAGO_ONLINE });
        */
    });

    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        $('#PERSONAL_AERONAUTICO').val("");
        $('#NUMERO_DOCUMENTO').val("");

        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    

    $('#header-chb').change(function (ev) {
        console.log('check');
        var checked = ev.target.checked;
        $('.checkbox').each(function (idx, item) {
            if (checked) {
                if (!($(item).closest('tr').is('.k-state-selected'))) {
                    $(item).click();
                }
            } else {
                if ($(item).closest('tr').is('.k-state-selected')) {
                    $(item).click();
                }
            }
        });

        CountSelected();

    });
});




function selectRow(var_checked) {
    
    //$("#divErrorInfraccion").hide();

    var checked = var_checked.checked,
    row = $(var_checked).closest("tr");

    var grid = $("#ajaxDiv>div").data("kendoGrid");
    var selectedItem = grid.dataItem(row);

    if (checked) {
        row.addClass("k-state-selected");
        checkedIds[selectedItem.ID_PAGO_ONLINE] = { "ID_PAGO_ONLINE": selectedItem.ID_PAGO_ONLINE, "XID_LICENCIA": selectedItem.XID_LICENCIA };

    } else {
        delete checkedIds[selectedItem.ID_PAGO_ONLINE];
        row.removeClass("k-state-selected");
    }

    CountSelected();
}

function CountSelected() {
    var count = $('.checkbox').filter(':checked').length;
    if(count>0)
        $("#selectedItems").html('<label class="control-label text-primary">'+count+' registros seleccionados </label>');
    else
        $("#selectedItems").html('');
}
$(".KendoCombo").css("width", "100%").kendoComboBox({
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

var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_FILE_OPERACION", hidden: true },
            { field: "ID_PERSONA_JURIDICA", width: "85px", title: "ID<br> OPERADOR" },
            { field: "RAZON_SOCIAL", width: "250px", title: "OPERADOR" },
            { field: "DESC_FECHA_OPERACION", width: "110px", title: "FECHA <br> OPERACIÓN" },
            { field: "DESC_FORMATO", width: "250px", title: "TIPO FORMATO" },
            { field: "STR_FEC_REG", width: "100px", title: "FECHA DE<br> CARGA" },
            {
                title: "<div align=center><strong>ACCIÓN</strong></div>",
                template: "<div align=center> " +
                          "# if (FLG_ESTADO == true) {# <a class='btn btn-danger btn-sm k-grid-RptRemove' data-toggle='tooltip' data-placement='bottom' title='Eliminar Operaciones'><span class='glyphicon fa fa-trash-o'></span></a># } " +
                          " else {# <span class='text-danger control-label'>Eliminado</span> # }# " +
                          "</div>",
                width: 85
            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/OperacionVuelo/ListarHistorialCarga",
                        type: "GET",
                        data: function () {
                            return {
                                XPERSONA_JURIDICA: $("#XPERSONAJURIDICA").data("kendoComboBox").value(),
                                XID_TIPO_FORMATO: $("#XID_FORMATO_OPERACION").data("kendoComboBox").value(),
                                XANO: $("#XANO").data("kendoComboBox").value(),
                                XMES: $("#XMES").data("kendoComboBox").value()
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


    $("#BusquedaHistorial").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnClearFilter").click(function () {
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                $("#XPERSONAJURIDICA").data("kendoComboBox").value('');
                $("#XID_FORMATO_OPERACION").data("kendoComboBox").value('');
                $("#XANO").data("kendoComboBox").value('');
                $("#XMES").data("kendoComboBox").value('');
                ajaxGrid.Refresh();
            }
        });
        
    });

    $("#ajaxDiv").on("click", ".k-grid-RptRemove", function (e) {
        e.preventDefault();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#ajaxDiv");
        var selectedItem = grid.dataItem(selectedRows[0]);

        if (selectedItem != undefined) {
            bootbox.confirm("¿Estas seguro de eliminar la Carga?", function (result) {
                if (result) {


                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/OperacionVuelo/RemoveOperacion',
                        type: 'POST',
                        data: JSON.stringify({ XID_FILE_OPERACION: selectedItem.XID_FILE_OPERACION }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorHitorial", "ulListaErrorHistorial", data.errores);
                            } else {
                                ajaxGrid.Refresh();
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
        }
        else {
            bootbox.alert("Seleccione almenos una Carga");
        }

    });

});


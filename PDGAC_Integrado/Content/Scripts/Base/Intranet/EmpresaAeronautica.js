var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XPERSONAJURIDICA", hidden: true },
            { field: "ID_PERSONA_JURIDICA", title: "<div align=center>CODIGO</div>", width: "80px", template: "<div align='center'>#: ID_PERSONA_JURIDICA #</div>" },
            { field: "RAZON_SOCIAL", title: "RAZON SOCIAL" },
            { field: "NOMBRE_COMERCIAL", title: "NOMBRE COMERCIAL" },
            { field: "DIRECCION", title: "DIRECCION" },
            { field: "RUC", title: "RUC", width: "120px" }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Intranet/ListarEmpresaAeronautica",
                        type: "GET",
                        data: function () {
                            return {
                                RAZON_SOCIAL: $('#RAZON_SOCIAL').val(),
                                RUC: $('#RUC').val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL",
                    model: { id: "XPERSONAJURIDICA" }
                },
                serverPaging: true
            },
            columns: columnOptions,
            selectable: true,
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

        grid.data("kendoGrid").dataSource.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();

$(function () {
    ajaxGrid.Initialize();

    $("#BuscarEmpresa").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/Intranet/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });
});
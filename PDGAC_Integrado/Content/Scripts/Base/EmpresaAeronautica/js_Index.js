var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XPERSONAJURIDICA", hidden: true },
            { field: "ID_PERSONA_JURIDICA", title: "CODIGO", width: "120px" },
            { field: "RAZON_SOCIAL", title: "RAZON SOCIAL" },
            { field: "RUC", title: "RUC", width: "120px" }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/EmpresaAeronautica/ListarEmpresaAeronautica",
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
                pageSize: 20,
                refresh: true,
                messages: {
                    refresh: "Actualizar la ventana."
                }
            }
        };

        grid.kendoGrid(gridOptions).delegate("tbody>tr", "click", function (e) {
            var row = e.currentTarget;
            var selectedItem = grid.data("kendoGrid").dataItem(row);
            console.log(selectedItem.RAZON_SOCIAL);
            $("#INDEX_HORAS_VUELO").data("url", "/EmpresaAeronautica/IndexHorasVuelo?XPERSONAJURIDICA=" + selectedItem.XPERSONAJURIDICA + "&RAZON_SOCIAL=" + selectedItem.RAZON_SOCIAL).prop("disabled", false);
            $("#CARGA_HORAS_VUELO").data("url", "/EmpresaAeronautica/CargaHorasVuelo?XPERSONAJURIDICA=" + selectedItem.XPERSONAJURIDICA + "&RAZON_SOCIAL=" + selectedItem.RAZON_SOCIAL).prop("disabled", false);
            $("#REPORTE_EMPRESA").data("url", "/EmpresaAeronautica/ReporteEmpresaAeronautica?XPERSONAJURIDICA=" + selectedItem.XPERSONAJURIDICA).prop("disabled", false);
            $("#TIPO_MODELO_AERONAVE").data("url", "/EmpresaAeronautica/ModeloTipoAeronave?XPERSONAJURIDICA=" + selectedItem.XPERSONAJURIDICA).prop("disabled", false);
        });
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

//function ReporteEmpresa() {
//    var data = {
//        RAZON_SOCIAL: $('#RAZON_SOCIAL').val(),
//        RUC: $('#RUC').val()
//    };

//    $.ajax({
//        dataType: "json",
//        url: "/EmpresaAeronautica/TestConnection",
//        success: function (data) {
//            ajaxGrid.Refresh();
//            $("#INDEX_HORAS_VUELO").prop("disabled", true);
//            $("#CARGA_HORAS_VUELO").prop("disabled", true);
//        }
//    });

//    window.open("/EmpresaAeronautica/ReporteEmpresaAeronautica?" + $.param(data));
//}

$(function () {
    ajaxGrid.Initialize();

    $("#BUSCAR_EMPRESA_AERONAUTICA").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/EmpresaAeronautica/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
                $("#INDEX_HORAS_VUELO").prop("disabled", true);
                $("#CARGA_HORAS_VUELO").prop("disabled", true);
                $("#REPORTE_EMPRESA").prop("disabled", true);
                $("#TIPO_MODELO_AERONAVE").prop("disabled", true);
            }
        });
    });

    $("#INDEX_HORAS_VUELO").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#CARGA_HORAS_VUELO").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#REPORTE_EMPRESA").on("click", function (e) {
        e.preventDefault();

        window.open($(this).data('url'));
    });

    $("#TIPO_MODELO_AERONAVE").on("click", function (e) {
        
            var url = $(this).data('url');
            console.log(url);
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

        
    });

});
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XPERSONAJURIDICA", hidden: true },
            { field: "ID_PERSONA_JURIDICA", title: "CODIGO", width: "120px" },
            { field: "RAZON_SOCIAL", title: "RAZON SOCIAL", width: "230px" },
            { field: "NOMBRE_COMERCIAL", title: "NOMBRE COMERCIAL", width: "230px" },
            { field: "RUC", title: "RUC", width: "120px" }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/EmpresaRegulacion/ListarEmpresaAeronautica",
                        type: "GET",
                        data: function () {
                            return {
                                RAZON_SOCIAL: $('#RAZON_SOCIAL').val(),
                                NOMBRE_COMERCIAL: $('#NOMBRE_COMERCIAL').val(),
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

            $("#CARGA_OPERACIONES_VUELO").data("url", "/EmpresaRegulacion/CargaOperacionesVuelo?XPERSONAJURIDICA=" + selectedItem.XPERSONAJURIDICA + "&RAZON_SOCIAL=" + selectedItem.RAZON_SOCIAL.replace("&", "*")).prop("disabled", false);
            $("#DETALLE_EMPRESA").attr("data-url", "/EmpresaRegulacion/VerDatosAdicionales?XPERSONAJURIDICA=" + selectedItem.XPERSONAJURIDICA).prop("disabled", false);
            $("#REPORTE_EMPRESA").prop("disabled", false);
            $("#DETALLE_EMPRESA").prop("disabled", false);
            $(".frmReporte").attr("data-value", selectedItem.XPERSONAJURIDICA);

        });
    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        $("#REPORTE_EMPRESA").prop("disabled", true);
        $("#DETALLE_EMPRESA").prop("disabled", true);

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
//            $("#CARGA_OPERACIONES_VUELO").prop("disabled", true);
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
                $("#CARGA_OPERACIONES_VUELO").prop("disabled", true);
                $("#REPORTE_EMPRESA").prop("disabled", true);
            }
        });
    });

    $("#INDEX_HORAS_VUELO").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#CARGA_OPERACIONES_VUELO").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $(".frmReporte").on("click", function (e) {
        e.preventDefault();

        var url = $(this).attr('data-url') + '&XPERSONAJURIDICA=' + $(this).attr('data-value');

        window.open(url);
    });


    $("#btnExport").click(function () {
        fn_Exportar();
    });
});

function fn_Exportar() {

    var In_Ruc = $.trim($("#RUC").val());
    var In_RazonSocial = $.trim($("#RAZON_SOCIAL").val());
    var In_NombreComercial = $.trim($("#NOMBRE_COMERCIAL").val());

    var strRuta = "/EmpresaRegulacion/ExportEmpresasDRPA?"
    strRuta += "In_Ruc=" + In_Ruc;
    strRuta += "&In_RazonSocial=" + In_RazonSocial;
    strRuta += "&In_NombreComercial=" + In_NombreComercial;

    window.open(strRuta);
}
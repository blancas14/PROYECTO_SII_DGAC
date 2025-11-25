var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_PERSONAL_AERONAUTICO", hidden: true },
            { field: "ID_PERSONAL_AERONAUTICO", title: "CODIGO", width: "120px" },
            { field: "DESC_TIPO_DOCUMENTO", title: "TIPO DOC.", width: "120px" },
            { field: "NUMERO_DOCUMENTO", title: "Nº DOC.", width: "120px" },
            { field: "NOMBRE_COMPLETO", title: "PERSONAL AERONAUTICO", width: "300px" },
            { field: "XFECHA_NACIMIENTO", title: "FEC. DE NAC", width: "120px" },
            { field: "DESC_TIPO_GENERO", title: "SEXO", width: "120px" },
            { field: "FLG_ESTADO", title: "ACTIVO?", width: "120px", template: '<div style="text-align:center"><input type="checkbox" #= FLG_ESTADO ? "checked=checked" : "" # disabled="disabled" ></input></div>' }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/PersonalAeronautico/ListarPersonalAeronautico",
                        type: "GET",
                        data: function () {
                            return {
                                ID_TIPO_DOCUMENTO: $('#ID_TIPO_DOCUMENTO').val(),
                                NUMERO_DOCUMENTO: $('#NUMERO_DOCUMENTO').val(),
                                APELLIDOS: $("#APELLIDOS").val(),
                                NOMBRE_COMPLETO: $('#NOMBRE_COMPLETO').val(),
                                ID_PERSONA_JURIDICA: $('#ID_PERSONA_JURIDICA').val(),
                                ID_TIPO_FUNCION: $('#ID_TIPO_FUNCION').val(),
                                ID_PERSONAL_AERONAUTICO: $('#ID_PERSONAL_AERONAUTICO').val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL",
                    model: { id: "XID_PERSONAL_AERONAUTICO" }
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
            selectable: true,
            pageable: {
                pageSize: 20
            }
        };

        grid.kendoGrid(gridOptions).delegate("tbody>tr", "click", function (e) {
            var row = e.currentTarget;
            var selectedItem = grid.data("kendoGrid").dataItem(row);

            $("#INDEX_RESUMEN_PERSONAL").data("url", "/PersonalAeronautico/ResumenPersonalTecnico?XID_PERSONAL_AERONAUTICO=" + selectedItem.XID_PERSONAL_AERONAUTICO + "&XNUMERO_DOCUMENTO=" + selectedItem.XNUMERO_DOCUMENTO).prop("disabled", false);
            $("#MODAL_EDITAR_PERSONAL").data("url", "/PersonalAeronautico/EditarPersonal?XID_PERSONAL_AERONAUTICO=" + selectedItem.XID_PERSONAL_AERONAUTICO).prop("disabled", false);
            $("#INDEX_VINCULO_LABORAL").data("url", "/VinculoLaboral/IndexVinculoLaboral?XID_PERSONAL_AERONAUTICO=" + selectedItem.XID_PERSONAL_AERONAUTICO).prop("disabled", false);
            $("#INDEX_LICENCIA_HABILTACION").data("url", "/LicenciaHabilitacion/IndexTecnico?XID_PERSONAL_AERONAUTICO=" + selectedItem.XID_PERSONAL_AERONAUTICO).prop("disabled", false);
            $("#INDEX_EVALUACION_MEDICA").data("url", "/EvaluacionMedica/Index?XNUMERO_DOCUMENTO=" + selectedItem.XNUMERO_DOCUMENTO).prop("disabled", false);
            $("#INDEX_HORAS_VUELO").data("url", "/HorasVuelo/IndexHorasVuelo?XID_PERSONAL_AERONAUTICO=" + selectedItem.XID_PERSONAL_AERONAUTICO).prop("disabled", false);
            $("#INDEX_EXPEDIENTE_DIG").data("url", "/Expediente/Index?XID_PERSONAL_AERONAUTICO=" + selectedItem.XID_PERSONAL_AERONAUTICO).prop("disabled", false);
        });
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

function ReportePersonal() {
    window.open("/PersonalAeronautico/ReportePersonalAeronautico");
}

function ActivarComboBox() {
    var isTrue = ($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() != "") ? true : false;

    $("#ID_TIPO_FUNCION").data("kendoComboBox").enable(isTrue);

    isTrue = ($("#ID_TIPO_DOCUMENTO").data("kendoComboBox").value() != "") ? true : false;

    $("#NUMERO_DOCUMENTO").prop("readonly", !isTrue);
}
$(function () {
    ajaxGrid.Initialize();

    if ($("#ID_PERSONAL_AERONAUTICO").val() == 0) {
        $("#ID_PERSONAL_AERONAUTICO").val("");
    }

    $("#ID_TIPO_DOCUMENTO").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TIPO_DOCUMENTO",
        filter: "contains",
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());

            var isTrue = (dataItem.ID_TIPO_DOCUMENTO != "") ? false : true;

            $("#NUMERO_DOCUMENTO").prop("readonly", isTrue);

            $("#NUMERO_DOCUMENTO").val("");
        }
    });

    $("#NUMERO_DOCUMENTO").prop("readonly", true);

    $("#ID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "ID_PERSONA_JURIDICA",
        filter: "contains",
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());

            var isTrue = (dataItem.ID_PERSONA_JURIDICA != "") ? true : false;

            $("#ID_TIPO_FUNCION").data("kendoComboBox").enable(isTrue);

            $("#ID_TIPO_FUNCION").data("kendoComboBox").value(null);
        }
    });

    
    $("#ID_TIPO_FUNCION").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TIPO_FUNCION",
        filter: "contains",
        enable: false
    });

    ActivarComboBox();

    $("#BUSCAR_PERSONAL_AERONAUTICO").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/PersonalAeronautico/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();

                $("#INDEX_RESUMEN_PERSONAL").prop("disabled", true);
                $("#MODAL_EDITAR_PERSONAL").prop("disabled", true);
                $("#INDEX_VINCULO_LABORAL").prop("disabled", true);
                $("#INDEX_LICENCIA_HABILTACION").prop("disabled", true);
                $("#INDEX_EVALUACION_MEDICA").prop("disabled", true);
                $("#INDEX_HORAS_VUELO").prop("disabled", true);
                $("#INDEX_EXPEDIENTE_DIG").prop("disabled", true);
            }
        });
    });

    $("#INDEX_VINCULO_LABORAL").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#MODAL_EDITAR_PERSONAL").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#INDEX_LICENCIA_HABILTACION").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#INDEX_EVALUACION_MEDICA").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#INDEX_EXPEDIENTE_DIG").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#INDEX_HORAS_VUELO").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });

    $("#INDEX_RESUMEN_PERSONAL").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });
});
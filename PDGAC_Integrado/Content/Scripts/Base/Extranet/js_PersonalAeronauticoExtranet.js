var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_PERSONAL_AERONAUTICO", hidden: true },
            { field: "ID_PERSONAL_AERONAUTICO", title: "<div align=center>CODIGO</div>", width: "80px", template: "<div align='center'>#: ID_PERSONAL_AERONAUTICO #</div>" },
            { field: "DESC_TIPO_DOCUMENTO", title: "TIPO DOC.", width: "120px" },
            { field: "NUMERO_DOCUMENTO", title: "Nº DOC.", width: "100px" },
            { field: "NOMBRE_COMPLETO", title: "PERSONAL AERONAUTICO" },
            { field: "XFECHA_NACIMIENTO", title: "FEC. DE NAC", width: "100px" },
            { field: "DESC_TIPO_GENERO", title: "SEXO", width: "120px" },
            { field: "FLG_ESTADO", title: "<div align=center>ACTIVO?</div>", width: "100px", template: '<div align=center><input type="checkbox" #= FLG_ESTADO ? "checked=checked" : "" # disabled="disabled" ></input></div>' }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Extranet/ListarPersonalAeronautico",
                        type: "GET",
                        data: function () {
                            return {
                                ID_TIPO_DOCUMENTO: $('#ID_TIPO_DOCUMENTO').val(),
                                NUMERO_DOCUMENTO: $('#NUMERO_DOCUMENTO').val(),
                                APELLIDOS: $("#APELLIDOS").val(),
                                NOMBRE_COMPLETO: $('#NOMBRE_COMPLETO').val(),
                                ID_PERSONA_JURIDICA: $('#ID_PERSONA_JURIDICA').val(),
                                ID_TIPO_FUNCION: $('#ID_TIPO_FUNCION').val()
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

            $("#INDEX_RESUMEN_PERSONAL").data("url", "/Extranet/ConsultaLicenciasHabilitaciones?XID_PERSONAL_AERONAUTICO=" + selectedItem.XID_PERSONAL_AERONAUTICO + "&XNUMERO_DOCUMENTO=" + selectedItem.XNUMERO_DOCUMENTO).prop("disabled", false);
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

function ActivarComboBox() {
    //var isTrue = ($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() != "") ? true : false;

    $("#ID_TIPO_FUNCION").data("kendoComboBox").enable(true);

    isTrue = ($("#ID_TIPO_DOCUMENTO").data("kendoComboBox").value() != "") ? true : false;

    $("#NUMERO_DOCUMENTO").prop("readonly", !isTrue);
}
$(function () {
    ajaxGrid.Initialize();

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
    /*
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
    */

    $("#ID_TIPO_FUNCION").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TIPO_FUNCION",
        filter: "contains",
        enable: false
    });

    ActivarComboBox();

    $("#BuscarPersonal").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/PersonalAeronautico/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();

                $("#INDEX_RESUMEN_PERSONAL").prop("disabled", true);
            }
        });
    });

    $("#INDEX_RESUMEN_PERSONAL").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", $(this).data('url'));
    });
});
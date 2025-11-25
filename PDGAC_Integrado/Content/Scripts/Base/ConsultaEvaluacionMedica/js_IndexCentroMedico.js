var total = 0;
var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "ID_PACIENTE", hidden: true },
            { field: "PAC_APELLIDO_PATERNO", title: "AP. PATERNO" },
            { field: "PAC_APELLIDO_MATERNO", title: "AP. MATERNO" },
            { field: "PAC_NOMBRES", title: "NOMBRES" },
            { field: "DES_TIPO_DOCUMENTO", title: "TIP. DOCUMENTO" },
            { field: "PAC_NUMERO_DOCUMENTO", title: "NRO DOCUMENTO" },
            { field: "XFECHA_NACIMIENTO", hidden: true },
            { field: "PAC_LUGAR_NAC", hidden: true },
            { field: "PAC_NACIONALIDAD", hidden: true },
            { field: "PAC_DIRECCION", hidden: true },
            { field: "PAC_TELEFONO", hidden: true },
            { field: "PAC_CELULAR", hidden: true },
            { field: "PAC_GRUPO_SANGUINEO", hidden: true },
            { field: "DESC_COLOR_CABELLO", hidden: true },
            { field: "DESC_TIPO_FISICO", hidden: true },
            { field: "DESC_COLOR_OJOS", hidden: true },
            { field: "DESC_TIPO_GENERO", hidden: true }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/CentroMedicoAutorizado/ListarPaciente",
                        type: "GET",
                        data: function () {
                            return {
                                ID_PERSONA_JURIDICA: $('#ID_PERSONA_JURIDICA').val(),
                                ID_LOCAL_MEDICO: $('#ID_LOCAL_MEDICO').val(),
                                PAC_APELLIDO_PATERNO: $('#PAC_APELLIDO_PATERNO').val(),
                                PAC_APELLIDO_MATERNO: $("#PAC_APELLIDO_MATERNO").val(),
                                PAC_NOMBRES: $('#PAC_NOMBRES').val(),
                                ID_TIPO_DOCUMENTO: $('#ID_TIPO_DOCUMENTO').val(),
                                XNUMERO_DOCUMENTO: $('#XNUMERO_DOCUMENTO').val(),
                                XFEC_EVALUACION: $('#XFEC_EVALUACION').val(),
                                XFEC_VENCIMIENTO: $('#XFEC_VENCIMIENTO').val(),
                                ID_TIPO_MOTIVO_EVA_LIC: $('#ID_TIPO_MOTIVO_EVA_LIC').val(),
                                ID_TIPO_CLASE: $('#ID_TIPO_CLASE').val(),
                                IMC: $('#IMC').val(),
                                ID_RESULTADO_EVALUACION: $('#ID_RESULTADO_EVALUACION').val(),
                                XFECHA_CARGA: $('#XFECHA_CARGA').val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL",
                    model: { id: "ID_PACIENTE" }
                },
                requestStart: function () {
                    if (!total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!total) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            detailTemplate: kendo.template($("#template").html()),
            detailInit: function (e) {
                var detailRow = e.detailRow;

                detailRow.find(".tabstrip").kendoTabStrip({
                    animation: {
                        open: { effects: "fadeIn" }
                    }
                });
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

            $("#MODAL_EVALUACION").data("url", "/CentroMedicoAutorizado/ListarEvaluacion?ID_PACIENTE=" + selectedItem.ID_PACIENTE).prop("disabled", false);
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

$(function () {
    $("#XFEC_EVALUACION, #XFEC_VENCIMIENTO, #XFECHA_CARGA").css("width", "100%").kendoDatePicker();

    $("#ID_LOCAL_MEDICO").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);
    
    $("#ID_TIPO_DOCUMENTO").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);

    $("#ID_TIPO_MOTIVO_EVA_LIC").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);

    $("#ID_TIPO_CLASE").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);

    $("#IMC").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);

    $("#ID_RESULTADO_EVALUACION").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);

    ajaxGrid.Initialize();

    $("#BUSCAR_POSTULANTE_EVAL").submit(function (e) {
        e.preventDefault();

        if (validar()) {
            $.ajax({
                dataType: "json",
                url: "/CentroMedicoAutorizado/TestConnection",
                success: function (data) {
                    $("#MODAL_EVALUACION").prop("disabled", true);

                    ajaxGrid.Refresh();
                }
            });
        }
    });

    function validar() {

        $(".valError").removeClass("valError");
        var objData = [];
        var flg = true;

        if ($("#XFECHA_CARGA").val() != "" && !kendo.parseDate($("#XFECHA_CARGA").val())) {
            flg = false;
            $("#XFECHA_CARGA").addClass("valError");
            objData.push({ "XFECHA_CARGA": [{ ErrorMessage: "Fecha de Carga Incorrecta" }] })
        }

        if ($("#XFEC_EVALUACION").val() != "" && !kendo.parseDate($("#XFEC_EVALUACION").val())) {
            flg = false;
            $("#XFEC_EVALUACION").addClass("valError");
            objData.push({ "XFEC_EVALUACION": [{ ErrorMessage: "Fecha de Evaluacion Incorrecta" }] })
        }

        if ($("#XFEC_VENCIMIENTO").val() != "" && !kendo.parseDate($("#XFEC_VENCIMIENTO").val())) {
            flg = false;
            $("#XFEC_VENCIMIENTO").addClass("valError");
            objData.push({ "XFEC_VENCIMIENTO": [{ ErrorMessage: "Fecha de Vencimiento Incorrecta" }] })
        }

        if (flg) {
            $("#divErrorReporte").hide();
        }
        else {
            $("#divErrorReporte").html('<strong>No se puede Mostrar la Busqueda</strong><ul id="ulListaErrorReporte"></ul>');
            errorAddJS("divErrorReporte", "ulListaErrorReporte", objData)
        }

        return flg;
    }

    $("#MODAL_EVALUACION").on("click", function (e) {
        e.preventDefault();

        var url = $(this).data('url');

        $.ajax({
            url: url,
            data: {
                ID_PERSONA_JURIDICA: $('#ID_PERSONA_JURIDICA').val(),
                ID_LOCAL_MEDICO: $('#ID_LOCAL_MEDICO').val(),
                PAC_APELLIDO_PATERNO: $('#PAC_APELLIDO_PATERNO').val(),
                PAC_APELLIDO_MATERNO: $("#PAC_APELLIDO_MATERNO").val(),
                PAC_NOMBRES: $('#PAC_NOMBRES').val(),
                ID_TIPO_DOCUMENTO: $('#ID_TIPO_DOCUMENTO').val(),
                XNUMERO_DOCUMENTO: $('#XNUMERO_DOCUMENTO').val(),
                XFEC_EVALUACION: $('#XFEC_EVALUACION').val(),
                XFEC_VENCIMIENTO: $('#XFEC_VENCIMIENTO').val(),
                ID_TIPO_MOTIVO_EVA_LIC: $('#ID_TIPO_MOTIVO_EVA_LIC').val(),
                ID_TIPO_CLASE: $('#ID_TIPO_CLASE').val(),
                IMC: $('#IMC').val(),
                ID_RESULTADO_EVALUACION: $('#ID_RESULTADO_EVALUACION').val(),
                XFECHA_CARGA: $('#XFECHA_CARGA').val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(".seccionModal").html(data);
                $(".contenedor").modal('show');
            }
        });
    });
});
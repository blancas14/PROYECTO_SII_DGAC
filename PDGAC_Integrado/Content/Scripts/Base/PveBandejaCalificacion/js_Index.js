$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#NOMBRE_COMPLETO").css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/PveEvaluacionComling/AjaxSelectUsuarioPve",
                parameterMap: function (options, operation) {
                    return {
                        NOMBRE_COMPLETO: options.filter.filters[0].value
                    };
                }
            }
        },
        change: function (e) {
            var selectedValue = this.value();

            $("#XID_USUARIO_PVE").val("");

            $.each(this.dataSource.view(), function (index, item) {
                if (selectedValue.toUpperCase() == item.NOMBRE_COMPLETO.toUpperCase()) {
                    $("#XID_USUARIO_PVE").val(item.XID_USUARIO_PVE);
                }
            });

            !$("#XID_USUARIO_PVE").val() && this.value("");
        }
    });

    $("#XID_EXAMEN_COMLING_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_EXAMEN_COMLING_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_ESTADO_EXAMEN_PVE").css("width", "100%").kendoDropDownList();

    buildGridEvaluacionComlingPve();

    $("#frmSearchEvaluacionComlingPve").submit(function (e) {
        e.preventDefault();
        buildGridEvaluacionComlingPve();
    });

    $("#frmSearchEvaluacionComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#NOMBRE_COMPLETO").data("kendoAutoComplete").value("");
        $("#XID_EXAMEN_COMLING_PVE").data("kendoComboBox").value("");
        $("#XID_ESTADO_EXAMEN_PVE").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        $("#XID_USUARIO_PVE").val("");
        buildGridEvaluacionComlingPve();
    });

    $("#gridEvaluacionComlingPve").on("click", ".k-grid-Asignar", function (e) {
        e.preventDefault();


        var grid = $("#gridEvaluacionComlingPve").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        bootbox.confirm("<b>¿Desea califar la evalaución " + dataItem.XID_EVALUACION_COMLING_PVE + "?</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/PveBandejaCalificacion/AjaxSaveAsignacion',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_EVALUACION_COMLING_PVE }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            cargarGrid();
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

});

function buildGridEvaluacionComlingPve() {
    $("#gridEvaluacionComlingPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveBandejaCalificacion/AjaxBandejaEvaluacionComlingPve"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_USUARIO_PVE: $("#XID_USUARIO_PVE").val(),
                    XID_EXAMEN_COMLING_PVE: $("#XID_EXAMEN_COMLING_PVE").val(),
                    XID_ESTADO_EXAMEN_PVE: $("#XID_ESTADO_EXAMEN_PVE").val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_EVALUACION_COMLING_PVE: { type: "string" },
                    XID_EXAMEN_COMLING_PVE: { type: "string" },
                    XID_USUARIO_PVE: { type: "string" },
                    XID_RESERVA_EXAMEN_PVE: { type: "string" },
                    XID_VERSION_EXAMEN_PVE: { type: "string" },
                    XID_TIPO_LICENCIA: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    COD_EVALUACION_COMLING: { type: "string" },
                    XFECHA_EVALUACION: { type: "string" },
                    NOMBRE_PC: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    DESC_EXAMEN_COMLING_PVE: { type: "string" },
                    ID_ESTADO_EXAMEN_PVE: { type: "number" },
                    DESC_ESTADO_EXAMEN_PVE: { type: "string" },
                    DESC_EVALUADOR: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridEvaluacionComlingPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_EVALUACION_COMLING_PVE",
                title: "XID_EVALUACION_COMLING_PVE",
                hidden: true
            }, {
                field: "COD_EVALUACION_COMLING",
                title: "TEST CODE",
                width: 100
            }, {

                field: "NOMBRE_COMPLETO",
                title: "USER",
                width: 150
            }, {

                field: "DESC_EXAMEN_COMLING_PVE",
                title: "TEST",
                template: kendo.template($("#template").html()),
                width: 250
            }, {

                field: "DESC_EVALUADOR",
                title: "EVALUATOR",
                width: 100
            }, {
                field: "FLG_ESTADO",
                title: "STATUS",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACTIONS</div>",
                template: "<button type='button' class='btn btn-default btn-sm k-grid-Asignar' data-toggle='tooltip' data-placement='bottom' title='CALIFICAR'><i class='fa fa-eye'></i></button> " +
                    "<button type='button' data-url='/PveEvaluacionComling/Details?XID_EVALUACION_COMLING_PVE=#=XID_EVALUACION_COMLING_PVE#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='TEST DETAILS'><i class='fa fa-eye'></i></button> " +
                    "<button type='button' data-url='/PveEvaluacionComling/SwitchEvaluacionComlingPve?XID_EVALUACION_COMLING_PVE=#=XID_EVALUACION_COMLING_PVE#' class='btn btn-danger btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='#if (FLG_ESTADO == true) {# CANCEL TEST  #} else {# RESTORE TEST #}#'><i class='#if (FLG_ESTADO == true) {# fa fa-times #} else {# fa fa-database #}#'></i></button> " +
                    "# if (FLG_REVISADO == true) {# <a href='/PveEvaluacionComling/DownloadRatingEvaluacionComlingPve?XID_EVALUACION_COMLING_PVE=#=XID_EVALUACION_COMLING_PVE#' class='btn btn-danger btn-outline btn-sm' data-toggle='tooltip' data-placement='bottom' title='RATING REPORT'><i class='fa fa-file-pdf-o'></i></a> # } else {# <a href='/PveEvaluacionComling/RatingEvaluacionComlingPve?XID_EVALUACION_COMLING_PVE=#=XID_EVALUACION_COMLING_PVE#' class='btn btn-info btn-sm' data-toggle='tooltip' data-placement='bottom' title='RATING REPORT'><i class='fa fa-sticky-note-o'></i></a> #} #",
                width: 150
            }]
    });
}

$(function () {
    $('[data-toggle="tooltip"]').tooltip();
    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();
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

    buildGridCalificacionComlingPve();

    $("#frmSearchCalificacionComlingPve").submit(function (e) {
        e.preventDefault();
        buildGridCalificacionComlingPve();
    });

    $("#frmSearchCalificacionComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#NOMBRE_COMPLETO").data("kendoAutoComplete").value("");
        $("#XID_EXAMEN_COMLING_PVE").data("kendoComboBox").value("");
        $("#XID_ESTADO_EXAMEN_PVE").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        $("#XID_USUARIO_PVE").val("");
        buildGridCalificacionComlingPve();
    });

    $("#frmInitEvaluacionComlingPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE", this).val()
        };
        console.log("objData", objData);
        $(location).prop("href", "/EvaluacionComling/Index?XID_EVALUACION_COMLING_PVE=" + objData.XID_EVALUACION_COMLING_PVE);
    });
});

function buildGridCalificacionComlingPve() {
    $("#gridCalificacionComlingPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveCalificacionComling/AjaxSearchCalificacionComlingPve"
            },
            parameterMap: function (options, operation) {
                return {
                    ID_ESTRUCTURA_EXAMEN_PVE: $("#ID_ESTRUCTURA_EXAMEN_PVE").val(),
                    ID_EVALUACION_COMLING_PVE: $("#ID_EVALUACION_COMLING_PVE").val(),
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
                    ID_EVALUACION_COMLING_PVE: { type: "string" },
                    ID_ESTRUCTURA_EXAMEN_PVE: { type: "string" },
                    XID_RATING_FORM_PVE: { type: "string" },
                    XID_RESERVA_EXAMEN_PVE: { type: "string" },
                    ID_VERSION_EXAMEN_PVE: { type: "string" },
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
                    FLG_REVISADO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    FUE_ASIGNADO: { type: "boolean" },
                    PUEDE_ASIGNARSE: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridCalificacionComlingPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "COD_EVALUACION_COMLING",
                title: "COD_EVALUACION_COMLING",
                hidden: true
            }, {
                field: "FEC_REG",
                title: "FECHA",
                template: kendo.template($("#template").html()),
                width: 200
            }, {

                field: "COD_EVALUACION_COMLING",
                title: "COD EVALUACIÓN",
                width: 150
            }, {

                field: "DESCRIPCION",
                title: "TIPO DE EVALUACIÓN",
             
                width: 250
            }, {

                field: "DESC_LENGUAJE_EXAMEN",
                title: "IDIOMA",
                width: 100
            },
            //{
            //    field: "FLG_ESTADO",
            //    title: "ESTADO",
            //    template: "# if (FLG_ESTADO == true) {# ENABLED # } else {# ACTIVO #} #",
            //    width: 80
            //},
            {
                field: "FLG_REVISADO",
                title: "REVISIÓN",
                template: "# if (FLG_REVISADO == 0) { # Pendiente # } else if (FLG_REVISADO == 2) { # En Proceso # } else if (FLG_REVISADO == 4) { # Finalizado # } else { # - # } #",
                width: 100
            },
            // {
            //     field: "OBSERVACIONES",
            //    title: "OBSERVACIONES", 
            //    width: 80
            //},
            {
                title: "<div align=center>ACTIÓN</div>",
                template: function (dataItem) {
                    let html = "";

                    if (dataItem.FUE_ASIGNADO) {
                        let textoBtn = dataItem.FLG_REVISADO == 4 ? "Ver Calificación" : "Calificar";
                        let textoInterRating = dataItem.FLG_REVISADO == 4 ? "Ver Inter-Rating" : "Inter-Rating";

                        //html += "<a href='/PveCalificacionComling/Home?XID_EVALUACION_COMLING_PVE=" + dataItem.ID_EVALUACION_COMLING_PVE +
                        //    "&XID_ESTRUCTURA_EXAMEN_PVE=" + dataItem.ID_ESTRUCTURA_EXAMEN_PVE +
                        //    "&XID_VERSION_EXAMEN_PVE=" + dataItem.ID_VERSION_EXAMEN_PVE +
                        //    "&XID_RATING_FORM_PVE=" + dataItem.XID_RATING_FORM_PVE +
                        //    "' class='btn btn-default btn-sm'><i class='fa fa-play'></i> " + textoBtn + "</a> ";

                        html += "<a href='/PveCalibracionTest/Index?XID_EVALUACION_COMLING_PVE=" + dataItem.ID_EVALUACION_COMLING_PVE +
                            "' class='btn btn-default btn-sm'><i class='fa fa-play'></i> " + textoBtn + "</a> ";

                        html += "<a href='/PveCalificacionComling/InterRating?XID_EVALUACION_COMLING_PVE=" + dataItem.ID_EVALUACION_COMLING_PVE +
                            "&XID_ESTRUCTURA_EXAMEN_PVE=" + dataItem.ID_ESTRUCTURA_EXAMEN_PVE +
                            "&XID_VERSION_EXAMEN_PVE=" + dataItem.ID_VERSION_EXAMEN_PVE +
                            "&XID_RATING_FORM_PVE=" + dataItem.XID_RATING_FORM_PVE +
                            "' class='btn btn-warning btn-sm'><i class='fa fa-random'></i> " + textoInterRating + "</a>";

                    } else if (dataItem.PUEDE_ASIGNARSE && !dataItem.FUE_ASIGNADO) {
                        html += "<button class='btn btn-success btn-sm btnAsignarMe' data-id='" + dataItem.ID_EVALUACION_COMLING_PVE + "'>" +
                            "<i class='fa fa-user-plus'></i> Asignarme</button>";
                    }

                    return html;
                },
                width: 150
            }]
    });
    $("#gridCalificacionComlingPve").on("click", ".btnAsignarMe", function () {
      
        const ID_EVALUACION_COMLING_PVE = $(this).data("id");

        $.ajax({
            url: "/PveCalificacionComling/AjaxSaveAsignacionUsuarioComlingPve",
            type: "POST",
            data: { XID_EVALUACION_COMLING_PVE: ID_EVALUACION_COMLING_PVE },
            success: function (response) { 
                if (response.Rpta) {
                    toastr.success(response.Message);
                    $("#gridCalificacionComlingPve").data("kendoGrid").dataSource.read();
                } else {
                    toastr.error(response.Message);
                }
            },
            error: function () {
                toastr.error("Ocurrió un error al intentar asignarse.");
            }
        });
    });
}


 
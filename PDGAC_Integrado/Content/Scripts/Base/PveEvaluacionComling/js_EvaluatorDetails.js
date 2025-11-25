$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildListEvaluatorsEvaluacionPve();
    buildListEvaluatorAsinagnadosPve();

    $("#frmSearchEvaluacionExamComlingPve").submit(function (e) {
        e.preventDefault();
        buildListEvaluatorsEvaluacionPve();
        buildListEvaluatorAsinagnadosPve();
    });

    $("#frmSearchEvaluacionExamComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#COD_EVALUACION").val("");
        buildListEvaluatorsEvaluacionPve();
        buildListEvaluatorAsinagnadosPve();
    });
    $("#btnEditarNroCalificador").click(function () {
        var input = $("#NRO_CALIFICADOR");
        var isReadOnly = input.prop("readonly");

        if (isReadOnly) {
            input.prop("readonly", false);
            $(this).html('<i class="fa fa-save"></i> Guardar');
        } else {
            var nuevoValor = input.val();

            $.ajax({
                url: '/PveEvaluacionComling/AjaxUpdateNroCalificador', // Ajusta según tu controlador
                type: 'POST',
                data: {
                    XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(), 
                    NRO_CALIFICADOR: nuevoValor
                },
                success: function (response) {
                    if (response.Rpta) {
                        toastr.success(response.Message || "Guardado exitosamente");
                        input.prop("readonly", true);
                        $("#btnEditarNroCalificador").html('<i class="fa fa-pencil"></i> Modificar');
                    } else {
                        toastr.warning(response.Message || "No se pudo guardar. Verifica los datos.");
                    }
                },
                error: function () {
                    toastr.error("Error al guardar");
                }
            });
        }
    });


    $(".move").click(function (e) {
        e.preventDefault();
        var listView = $(".list-group", "#listBoxBancoEvaluacionPve").data("kendoListView");
        var selected = listView.select();
        if (selected.length > 0) {
            var index = $(selected[0]).index();
            var dataItem = listView.dataSource.view()[index];
            
            var objData = {
                XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(), 
                XID_EVALUADOR_PVE: dataItem.XID_EVALUADOR_PVE
            };
             
            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/PveEvaluacionComling/AjaxSaveAsignacionEvaluatorComlingPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject(); // Bloquea UI
                },
                success: function (data) {
                    console.log(data);
                    $("#divError", "#frmSearchEvaluacionExamComlingPve").hide();

                    if (!data.Rpta) {  
                        toastr.warning(data.Message || "No se pudo guardar. Verifica los datos.");
                    } else { 
                        toastr.success(data.Message || "Asignación registrada correctamente"); 
                        buildListEvaluatorAsinagnadosPve();
                        buildListEvaluatorsEvaluacionPve();
                    }
                    desbloqObject(); // Desbloquea UI
                },
                error: function () {
                    desbloqObject();
                    showErrorModelState("frmSearchEvaluacionExamComlingPve", "Error de comunicación con el servidor.");
                }
            });
        }
    });

    $(".remove").click(function (e) {
        e.preventDefault();
        var listView = $(".list-group", "#listBoxEvaluacionExamComlingPve").data("kendoListView");
        var selected = listView.select();
        if (selected.length > 0) {
            var index = $(selected[0]).index();
            var dataItem = listView.dataSource.view()[index];
            console.log(dataItem);
            var objData = {
                XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(),
                XID_EVALUADOR_PVE: dataItem.ID_EVALUADOR_PVE
            };
            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/PveEvaluacionComling/AjaxDeleteAsignacionEvaluatorComlingPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $("#divError", "#frmSearchEvaluacionExamComlingPve").hide();
                    if (!data.Rpta) {
                        showErrorModelState("frmSearchEvaluacionExamComlingPve", data.Errors);
                    } else {
                        buildListEvaluatorsEvaluacionPve();
                        buildListEvaluatorAsinagnadosPve();
                    }
                    desbloqObject();
                }
            });
        }
    });

    $(".moveall").click(function (e) {
        e.preventDefault();
        bootbox.confirm("¿Está seguro de que desea continuar?", function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveEvaluacionExamComling/AjaxMoveAllEvaluacionExamComlingPve",
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            
                        } else {
                            buildListEvaluatorAsinagnadosPve();
                            buildListEvaluatorsEvaluacionPve();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });

    $(".removeall").click(function (e) {
        e.preventDefault();
        bootbox.confirm("¿Está seguro de que desea continuar?", function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveEvaluacionExamComling/AjaxRemoveAllEvaluacionExamComlingPve",
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {

                        } else {
                            buildListEvaluatorAsinagnadosPve();
                            buildListEvaluatorsEvaluacionPve();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

 
   
 

function buildListEvaluatorsEvaluacionPve() {
    $(".list-group", "#listBoxBancoEvaluacionPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveEvaluacionComling/AjaxSearchEvaluatorsComlingPve"
            },
            parameterMap: function (options, operation) {
                return {
                    ID_TIPO_EVALUADOR_PVE:0,// $("#ID_TIPO_EVALUADOR_PVE").val(),
                    FLG_ESTADO: true,// $("input[name=FLG_ESTADO]:checked").val(),
                    NumPag: 1,
                    CantRegxPag: 100,
                    XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val()
                };
            }
        },
        schema: {
            model: {
                fields: {
                    XID_EVALUADOR_PVE: { type: "string" }, // No mostrado, pero útil en lógica
                    NOMBRE_COMPLETO: { type: "string" },
                    DESC_TIPO_EVALUADOR_PVE: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        }
    }); 
    $(".list-group", "#listBoxBancoEvaluacionPve").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: `
            <div class="list-group-item">
                <div><strong>#: NOMBRE_COMPLETO #</strong></div>
                <div><small>#: DESC_TIPO_EVALUADOR_PVE #</small></div>
                <div><small>#: NUMERO_DOCUMENTO # - #: DESC_TIPO_DOCUMENTO #</small></div>
            </div>
        `,
        dataBound: function () {
            var total = $(".list-group", "#listBoxBancoEvaluacionPve").data("kendoListView").dataSource.total();;
            $(".info", "#listBoxBancoEvaluacionPve").html(total);
        }
    });
}

function buildListEvaluatorAsinagnadosPve() {
    $(".list-group", "#listBoxEvaluacionExamComlingPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveEvaluacionComling/AjaxSearchEvaluatorAsignadosPve"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_EVALUACION_COMLING_PVE: $("#XID_EVALUACION_COMLING_PVE").val(), 
                };
            }
        }
    });
    console.log(dataSource);
    $(".list-group", "#listBoxEvaluacionExamComlingPve").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: `
            <div class="list-group-item">
                <div><strong>#: NOMBRE_COMPLETO #</strong></div>
                <div><small>#: DESC_TIPO_EVALUADOR_PVE #</small></div>
                <div><small>#: NUMERO_DOCUMENTO # - #: DESC_TIPO_DOCUMENTO #</small></div>
            </div>
        `,
        dataBound: function () {
            var total = $(".list-group", "#listBoxEvaluacionExamComlingPve").data("kendoListView").dataSource.total();
            $(".info", "#listBoxEvaluacionExamComlingPve").html(total);
        }
    });
}
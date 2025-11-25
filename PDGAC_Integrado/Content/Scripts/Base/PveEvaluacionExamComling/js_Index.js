$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildListBoxBancoEvaluacionPve();
    buildListBoxEvaluacionExamComlingPve();

    $("#frmSearchEvaluacionExamComlingPve").submit(function (e) {
        e.preventDefault();
        buildListBoxBancoEvaluacionPve();
        buildListBoxEvaluacionExamComlingPve();
    });

    $("#frmSearchEvaluacionExamComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#COD_EVALUACION").val("");
        buildListBoxBancoEvaluacionPve();
        buildListBoxEvaluacionExamComlingPve();
    });

    $(".move").click(function (e) {
        e.preventDefault();
        var listView = $(".list-group", "#listBoxBancoEvaluacionPve").data("kendoListView");
        var selected = listView.select();
        if (selected.length > 0) {
            var index = $(selected[0]).index();
            var dataItem = listView.dataSource.view()[index];
            var objData = {
                COD_EVALUACION: dataItem.COD_EVALUACION
            };
            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/PveEvaluacionExamComling/AjaxSaveEvaluacionExamComlingPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $("#divError", "#frmSearchEvaluacionExamComlingPve").hide();
                    if (!data.Rpta) {
                        showErrorModelState("frmSearchEvaluacionExamComlingPve", data.Errors);
                    } else {
                        buildListBoxEvaluacionExamComlingPve();
                        buildListBoxBancoEvaluacionPve();
                    }
                    desbloqObject();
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
            var objData = {
                XID_EVALUACION_PVE: dataItem.XID_EVALUACION_PVE
            };
            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/PveEvaluacionExamComling/AjaxSaveEvaluacionExamComlingPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $("#divError", "#frmSearchEvaluacionExamComlingPve").hide();
                    if (!data.Rpta) {
                        showErrorModelState("frmSearchEvaluacionExamComlingPve", data.Errors);
                    } else {
                        buildListBoxBancoEvaluacionPve();
                        buildListBoxEvaluacionExamComlingPve();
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
                            buildListBoxEvaluacionExamComlingPve();
                            buildListBoxBancoEvaluacionPve();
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
                            buildListBoxEvaluacionExamComlingPve();
                            buildListBoxBancoEvaluacionPve();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

function buildListBoxBancoEvaluacionPve() {
    $(".list-group", "#listBoxBancoEvaluacionPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveEvaluacionExamComling/AjaxSearchBancoEvaluacionPve"
            },
            parameterMap: function (options, operation) {
                return {
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    COD_EVALUACION: $("#COD_EVALUACION").val()
                };
            }
        }
    });

    $(".list-group", "#listBoxBancoEvaluacionPve").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: '<div class="list-group-item">#: DESCRIPCION # <br> <strong>#: COD_EVALUACION #</strong></div>',
        dataBound: function () {
            var total = $(".list-group", "#listBoxBancoEvaluacionPve").data("kendoListView").dataSource.total();;
            $(".info", "#listBoxBancoEvaluacionPve").html(total);
        }
    });
}

function buildListBoxEvaluacionExamComlingPve() {
    $(".list-group", "#listBoxEvaluacionExamComlingPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveEvaluacionExamComling/AjaxSearchEvaluacionExamComlingPve"
            },
            parameterMap: function (options, operation) {
                return {
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    COD_EVALUACION: $("#COD_EVALUACION").val()
                };
            }
        }
    });

    $(".list-group", "#listBoxEvaluacionExamComlingPve").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: '<div class="list-group-item">#: DESCRIPCION # <br> <strong>#: COD_EVALUACION #</strong></div>',
        dataBound: function () {
            var total = $(".list-group", "#listBoxEvaluacionExamComlingPve").data("kendoListView").dataSource.total();
            $(".info", "#listBoxEvaluacionExamComlingPve").html(total);
        }
    });
}
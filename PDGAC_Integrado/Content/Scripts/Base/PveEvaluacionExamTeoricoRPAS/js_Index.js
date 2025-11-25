$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildListBoxBancoEvaluacionPve();
    buildListBoxEvaluacionExamTeoricoRPASPve();

    $("#frmSearchEvaluacionExamTeoricoRPASPve").submit(function (e) {
        e.preventDefault();
        buildListBoxBancoEvaluacionPve();
        buildListBoxEvaluacionExamTeoricoRPASPve();
    });

    $("#frmSearchEvaluacionExamTeoricoRPASPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#COD_EVALUACION").val("");
        buildListBoxBancoEvaluacionPve();
        buildListBoxEvaluacionExamTeoricoRPASPve();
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
                url: "/PveEvaluacionExamTeoricoRPAS/AjaxSaveEvaluacionExamTeoricoRPASPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $("#divError", "#frmSearchEvaluacionExamTeoricoRPASPve").hide();
                    if (!data.Rpta) {
                        showErrorModelState("frmSearchEvaluacionExamTeoricoRPASPve", data.Errors);
                    } else {
                        buildListBoxEvaluacionExamTeoricoRPASPve();
                        buildListBoxBancoEvaluacionPve();
                    }
                    desbloqObject();
                }
            });
        } else {
            bootbox.alert('<i class="fa fa-exclamation"></i><h3>No tiene seleccionado ninguna opcion</h3>');
        }
    });

    $(".remove").click(function (e) {
        e.preventDefault();
        var listView = $(".list-group", "#listBoxEvaluacionExamTeoricoRPASPve").data("kendoListView");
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
                url: "/PveEvaluacionExamTeoricoRPAS/AjaxSaveEvaluacionExamTeoricoRPASPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $("#divError", "#frmSearchEvaluacionExamTeoricoRPASPve").hide();
                    if (!data.Rpta) {
                        showErrorModelState("frmSearchEvaluacionExamTeoricoRPASPve", data.Errors);
                    } else {
                        buildListBoxBancoEvaluacionPve();
                        buildListBoxEvaluacionExamTeoricoRPASPve();
                    }
                    desbloqObject();
                }
            });
        } else {
            bootbox.alert('<i class="fa fa-exclamation"></i><h3>No tiene seleccionado ninguna opcion</h3>');
        }
    });

    $(".moveall").click(function (e) {
        e.preventDefault();
        bootbox.confirm('<i class="fa fa-exclamation"></i><h3>¿Está seguro de que desea continuar?</h3>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveEvaluacionExamTeoricoRPAS/AjaxMoveAllEvaluacionExamTeoricoRPASPve",
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            
                        } else {
                            buildListBoxEvaluacionExamTeoricoRPASPve();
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
        bootbox.confirm('<i class="fa fa-exclamation"></i><h3>¿Está seguro de que desea continuar?</h3>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveEvaluacionExamTeoricoRPAS/AjaxRemoveAllEvaluacionExamTeoricoRPASPve",
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {

                        } else {
                            buildListBoxEvaluacionExamTeoricoRPASPve();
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
                url: "/PveEvaluacionExamTeoricoRPAS/AjaxSearchBancoEvaluacionPve"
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

function buildListBoxEvaluacionExamTeoricoRPASPve() {
    $(".list-group", "#listBoxEvaluacionExamTeoricoRPASPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveEvaluacionExamTeoricoRPAS/AjaxSearchEvaluacionExamTeoricoRPASPve"
            },
            parameterMap: function (options, operation) {
                return {
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    COD_EVALUACION: $("#COD_EVALUACION").val()
                };
            }
        }
    });

    $(".list-group", "#listBoxEvaluacionExamTeoricoRPASPve").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: '<div class="list-group-item">#: DESCRIPCION # <br> <strong>#: COD_EVALUACION #</strong></div>',
        dataBound: function () {
            var total = $(".list-group", "#listBoxEvaluacionExamTeoricoRPASPve").data("kendoListView").dataSource.total();
            $(".info", "#listBoxEvaluacionExamTeoricoRPASPve").html(total);
        }
    });
}
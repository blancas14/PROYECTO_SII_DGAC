$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildListBoxBancoEvaluacionPve();
    buildListBoxEvaluacionExamTeoricoPve();

    $("#frmSearchEvaluacionExamTeoricoPve").submit(function (e) {
        e.preventDefault();
        buildListBoxBancoEvaluacionPve();
        buildListBoxEvaluacionExamTeoricoPve();
    });

    $("#frmSearchEvaluacionExamTeoricoPve").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#COD_EVALUACION").val("");
        buildListBoxBancoEvaluacionPve();
        buildListBoxEvaluacionExamTeoricoPve();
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
                url: "/PveEvaluacionExamTeorico/AjaxSaveEvaluacionExamTeoricoPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $("#divError", "#frmSearchEvaluacionExamTeoricoPve").hide();
                    if (!data.Rpta) {
                        showErrorModelState("frmSearchEvaluacionExamTeoricoPve", data.Errors);
                    } else {
                        buildListBoxEvaluacionExamTeoricoPve();
                        buildListBoxBancoEvaluacionPve();
                    }
                    desbloqObject();
                }
            });
        }
    });

    $(".remove").click(function (e) {
        e.preventDefault();
        var listView = $(".list-group", "#listBoxEvaluacionExamTeoricoPve").data("kendoListView");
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
                url: "/PveEvaluacionExamTeorico/AjaxSaveEvaluacionExamTeoricoPve",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $("#divError", "#frmSearchEvaluacionExamTeoricoPve").hide();
                    if (!data.Rpta) {
                        showErrorModelState("frmSearchEvaluacionExamTeoricoPve", data.Errors);
                    } else {
                        buildListBoxBancoEvaluacionPve();
                        buildListBoxEvaluacionExamTeoricoPve();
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
                    url: "/PveEvaluacionExamTeorico/AjaxMoveAllEvaluacionExamTeoricoPve",
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            
                        } else {
                            buildListBoxEvaluacionExamTeoricoPve();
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
                    url: "/PveEvaluacionExamTeorico/AjaxRemoveAllEvaluacionExamTeoricoPve",
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {

                        } else {
                            buildListBoxEvaluacionExamTeoricoPve();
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
                url: "/PveEvaluacionExamTeorico/AjaxSearchBancoEvaluacionPve"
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

function buildListBoxEvaluacionExamTeoricoPve() {
    $(".list-group", "#listBoxEvaluacionExamTeoricoPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveEvaluacionExamTeorico/AjaxSearchEvaluacionExamTeoricoPve"
            },
            parameterMap: function (options, operation) {
                return {
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    COD_EVALUACION: $("#COD_EVALUACION").val()
                };
            }
        }
    });

    $(".list-group", "#listBoxEvaluacionExamTeoricoPve").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: '<div class="list-group-item">#: DESCRIPCION # <br> <strong>#: COD_EVALUACION #</strong></div>',
        dataBound: function () {
            var total = $(".list-group", "#listBoxEvaluacionExamTeoricoPve").data("kendoListView").dataSource.total();
            $(".info", "#listBoxEvaluacionExamTeoricoPve").html(total);
        }
    });
}
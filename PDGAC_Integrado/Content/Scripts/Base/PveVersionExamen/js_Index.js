$(function () {
    $("body").tooltip({
        selector: '[data-toggle=tooltip]'
    });

    buildListViewVersionExamenPve();

    $("#frmSearchVersionExamenPve").submit(function (e) {
        e.preventDefault();
        buildListViewVersionExamenPve();
    });

    $("#frmSearchVersionExamenPve").on("reset", function (e) {
        e.preventDefault();
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildListViewVersionExamenPve();
    });

    $(".add").click(function (e) {
        e.preventDefault();
        bootbox.confirm({
            message: '<i class="fa fa-question"></i><h2>Are you sure you want to continue?</h2>',
            buttons: {
                confirm: {
                    label: "Accept",
                    className: "btn-primary"
                },
                cancel: {
                    label: "Cancel",
                    className: "btn-default"
                }
            },
            callback: function (result) {
                if (result) {
                    var objData = {
                        XID_EXAMEN_COMLING_PVE: $("#XID_EXAMEN_COMLING_PVE").val()
                    };
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/PveVersionExamen/AjaxSaveVersionExamenPve",
                        data: objData,
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.Rpta) {
                                bootbox.alert('<i class="fa fa-exclamation"></i><h2>' + data.Errors["*"] + '</h2>');
                            } else {
                                buildListViewVersionExamenPve();
                            }
                            desbloqObject();
                        }
                    });
                }
            }
        });
    });

    $(".toggle").click(function (e) {
        e.preventDefault();
        var listView = $(".list-group", "#listViewVersionExamenPve").data("kendoListView");
        var selected = listView.select();
        if (selected.length === 0) {
            return bootbox.alert('<i class="fa fa-exclamation"></i><h2>No option selected</h2>');
        }
        var index = $(selected[0]).index();
        var dataItem = listView.dataSource.view()[index];
        var objData = {
            XID_VERSION_EXAMEN_PVE: dataItem.XID_VERSION_EXAMEN_PVE,
            FLG_ESTADO: dataItem.FLG_ESTADO
        };
        var message = objData.FLG_ESTADO
            ? "You sure you want to deactivate this registration?" : "You sure you want to activate this registration?";

        bootbox.confirm({
            message: '<i class="fa fa-question"></i><h2>' + message + '</h2>',
            buttons: {
                confirm: {
                    label: "Accept",
                    className: "btn-primary"
                },
                cancel: {
                    label: "Cancel",
                    className: "btn-default"
                }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/PveVersionExamen/AjaxSaveVersionExamenPve",
                        data: objData,
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.Rpta) {
                                bootbox.alert('<i class="fa fa-exclamation"></i><h2>' + data.Errors["*"] + '</h2>');
                            } else {
                                buildListViewVersionExamenPve();
                            }
                            desbloqObject();
                        }
                    });
                }
            }
        });
    });

    $(".lock").click(function (e) {
        e.preventDefault();
        var listView = $(".list-group", "#listViewVersionExamenPve").data("kendoListView");
        var selected = listView.select();
        if (selected.length === 0) {
            return bootbox.alert('<i class="fa fa-exclamation"></i><h2>No option selected</h2>');
        }
        var index = $(selected[0]).index();
        var dataItem = listView.dataSource.view()[index];
        var objData = {
            XID_VERSION_EXAMEN_PVE: dataItem.XID_VERSION_EXAMEN_PVE
        };
        bootbox.confirm({
            message: '<i class="fa fa-question"></i><h2>Are you sure you want to close the selected version?</h2>',
            buttons: {
                confirm: {
                    label: "Accept",
                    className: "btn-primary"
                },
                cancel: {
                    label: "Cancel",
                    className: "btn-default"
                }
            },
            callback: function (result) {
                if (result) {
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/PveVersionExamen/AjaxLockVersionExamenPve",
                        data: objData,
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.Rpta) {
                                bootbox.alert('<i class="fa fa-exclamation"></i><h2>' + data.Errors["*"] + '</h2>');
                            } else {
                                buildListViewVersionExamenPve();
                            }
                            desbloqObject();
                        }
                    });
                }
            }
        });
    });
});

function buildListViewVersionExamenPve() {
    $(".list-group", "#listViewVersionExamenPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveVersionExamen/AjaxSearchVersionExamenPve"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_EXAMEN_COMLING_PVE: $("#XID_EXAMEN_COMLING_PVE").val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val()
                };
            }
        }
    });

    $(".list-group", "#listViewVersionExamenPve").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: kendo.template($("#template").html()),
        dataBound: function () {
            var total = $(".list-group", "#listViewVersionExamenPve").data("kendoListView").dataSource.total();
            $(".info", "#listViewVersionExamenPve").html(total);
        },
        change: function () {
            buildPartialVersionExamenPve();
        }
    });
}

function buildPartialVersionExamenPve() {
    $("#partialVersionExamenPve").html("");
    var listView = $(".list-group", "#listViewVersionExamenPve").data("kendoListView");
    var selected = listView.select();
    if (selected.length > 0) {
        var index = $(selected[0]).index();
        var dataItem = listView.dataSource.view()[index];
        var objData = {
            XID_VERSION_EXAMEN_PVE: dataItem.XID_VERSION_EXAMEN_PVE
        };
        $.ajax({
            type: "GET",
            dataType: "html",
            url: "/PveVersionExamen/PartialVersionExamenPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $("#partialVersionExamenPve").html(data);
            },
            complete: function (xhr, status) {
                desbloqObject();
            }
        });
    }
}
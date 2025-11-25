$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_USUARIO_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        dataValueField: "XID_USUARIO_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_CATEGORIA_RPAS_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_RPAS_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    buildPartialExamenTeoricoRpasPve();

    $("#frmSearchExamenTeoricoRpasPve").submit(function (e) {
        e.preventDefault();
        buildPartialExamenTeoricoRpasPve();
    });

    $("#frmSearchExamenTeoricoRpasPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_USUARIO_PVE").data("kendoComboBox").value("");
        $("#XID_CATEGORIA_RPAS_PVE").data("kendoComboBox").value("");
        buildPartialExamenTeoricoRpasPve();
    });

    //$.connection.hub.start().done(function () {
    //    console.log('Now connected, connection ID=' + $.connection.hub.id);
    //}).fail(function () {
    //    console.log('Could not Connect!');
    //});
});

//function updateExamenTeoricoRpasPve(connectionId, code, type) {
//    var controlMaquinaHub = $.connection.controlMaquinaHub;
//    if (type == 3) {
//        controlMaquinaHub.server.enableExamenTeoricoTo(connectionId, code);
//    }
//    if (type == 6) {
//        controlMaquinaHub.server.finishExamenTeoricoTo(connectionId);
//    }
//}

//function cancelExamenTeoricoRpasPve(connectionId) {
//    var controlMaquinaHub = $.connection.controlMaquinaHub;
//    controlMaquinaHub.server.cancelExamenTeoricoTo(connectionId);
//}

function buildPartialExamenTeoricoRpasPve() {
    $("#partialExamenTeoricoRpasPve").html("");

    var objData = {
        XID_USUARIO_PVE: $("#XID_USUARIO_PVE").val(),
        XID_CATEGORIA_RPAS_PVE: $("#XID_CATEGORIA_RPAS_PVE").val()
    };

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveMonitoreoExamTeoricoRPAS/PartialExamenTeoricoRpasPve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            
            $("#partialExamenTeoricoRpasPve").html(data);
        },
        complete: function (xhr, status) {
            desbloqObject();
        }
    });
}


